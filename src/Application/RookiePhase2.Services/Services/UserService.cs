using System.Globalization;
using System.Text;
using RookiePhase2.Services.Common.Exceptions;
using RookiePhase2.Contracts.Requests.Users;
using RookiePhase2.Domain.Abstraction;
using RookiePhase2.Domain.Enums;
using RookiePhase2.Services.Common.Models;
using RookiePhase2.Services.Validators.User;
using RookiePhase2.Contracts.Responses.Users;
using Microsoft.EntityFrameworkCore;

namespace RookiePhase2.Services.Services;

public class UserService(IUserRepository userRepository,
                        IValidatorService validatorService,
                        IPasswordHasher passwordHasher,
                        ICurrentUserService currentUserService) : IUserService
{
    public async Task<IPaginate<UserListItemResponse>> GetUsersAsync(GetUserListRequest request)
    {
        var admin = await userRepository.GetUserByIdAsync(currentUserService.UserId!.Value)
            ?? throw new NotFoundException("Admin user not found.");

        var sortDesc = request.SortDir.Equals("desc", StringComparison.OrdinalIgnoreCase);
        var page = await userRepository.GetUsersAsync(
            admin.Location, request.Search?.Trim(), request.Type,
            request.SortBy, sortDesc, request.Page, request.PageSize);

        return new Paginate<UserListItemResponse>
        {
            Page = page.Page,
            Size = page.Size,
            Total = page.Total,
            TotalPages = page.TotalPages,
            Items = page.Items.Select(u => new UserListItemResponse
            {
                Id = u.Id,
                StaffCode = u.StaffCode,
                FullName = $"{u.FirstName} {u.LastName}",
                Username = u.Username,
                JoinedDate = u.JoinedDate,
                Type = u.Role.ToString()
            }).ToList()
        };
    }

    public async Task<TResult<UserPageLookupResponse>> GetUserPageAsync(
        Guid id,
        GetUserPageLookupRequest request)
    {
        var admin = await userRepository.GetUserByIdAsync(currentUserService.UserId!.Value)
            ?? throw new NotFoundException("Admin user not found.");

        var sortDesc = request.SortDir.Equals("desc", StringComparison.OrdinalIgnoreCase);
        var orderedUserIds = await userRepository.GetOrderedUserIdsAsync(
            admin.Location,
            request.Search?.Trim(),
            request.Type,
            request.SortBy,
            sortDesc);

        var userIndex = orderedUserIds.FindIndex(userId => userId == id);
        if (userIndex < 0)
            return TResult<UserPageLookupResponse>.Failure("User not found.", ErrorCodes.NOT_FOUND);

        var totalCount = orderedUserIds.Count;
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)request.PageSize));
        var page = (userIndex / request.PageSize) + 1;

        return TResult<UserPageLookupResponse>.Success(new UserPageLookupResponse
        {
            UserId = id,
            Page = page,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
        });
    }

    public async Task<TResult> DisableUser(Guid id)
    {
        var user = await userRepository.GetUserByIdAsync(id);

        if (user == null)
            return TResult.Failure("User not found.", ErrorCodes.NOT_FOUND);

        if (user.Id == currentUserService.UserId)
        {
            return TResult.Failure("User can't disable yourself", ErrorCodes.BAD_REQUEST);
        }

        var hasActiveAssignments = user.AssignmentsReceived.Any(a =>
            a.State != AssignmentState.Declined &&
            a.State != AssignmentState.Returned);

        if (hasActiveAssignments)
            return TResult.Failure("Cannot disable user with valid assignments", ErrorCodes.BAD_REQUEST);

        await userRepository.DeleteAsync(user);
        await userRepository.SaveChangesAsync();

        return TResult.Success();
    }

    public async Task<TResult<User>> CreateUser(CreateUserRequest request)
    {

        CreateUserRequestValidator validator = new CreateUserRequestValidator();

        var validationResult = validator.Validate(request);
        if (!validationResult.IsValid)
        {
            var errors = string.Join(
                "\n",
                validationResult.Errors.Select(x => x.ErrorMessage)
            );

            return TResult<User>.Failure(errors);
        }
        await validatorService.ValidateAsync(request);
        if (!Enum.TryParse<Location>(currentUserService.Location, out var adminLocation))
            return TResult<User>.Failure("Invalid current user location claim.");

        const int maxRetry = 3;

        for (int attempt = 1; attempt <= maxRetry; attempt++)
        {
            User? user = null;
            try
            {
                string userName = await GenerateUserNameAsync(request.FirstName, request.LastName);

                int current_staff_number = await userRepository.GetLastestUserByStaffCodeAsync();
                user = new User
                {
                    StaffCode = GetStaffCode(current_staff_number),
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Gender = request.Gender,
                    Username = userName,
                    PasswordHashed = passwordHasher.Hash(GetPassword(userName, request.DateOfBirth)),
                    DateOfBirth = ParseDate(request.DateOfBirth),
                    Role = request.Type,
                    Location = adminLocation,
                    //Location = Location.HCM,
                    JoinedDate = ParseDate(request.JoinedDate),
                    HasChangedPasswordFirstTime = false,
                    CreatedAtUtc = DateTime.UtcNow
                };
                await userRepository.InsertAsync(user);
                await userRepository.SaveChangesAsync();
                return TResult<User>.Success(user);
            }
            catch (DbUpdateException) when (attempt < maxRetry)
            {
                if (user != null)
                    userRepository.Detach(user);
                continue;
            }
        }
        return TResult<User>.Failure(
            "Unable to create user because data was changed by another request.");
    }

    public async Task<TResult<User>> UpdateUserAsync(Guid id, UpdateUserRequest request)
    {
        var user = await userRepository.GetUserByIdAsync(id);
        Console.WriteLine(request.Type.ToString(), request.Gender.ToString());

        if (user == null)
            return TResult<User>.Failure("User not found.");

        var validator = new UpdateUserRequestValidator();
        var validationResult = validator.Validate(request);

        if (!validationResult.IsValid)
        {
            var errors = string.Join(
                "\n",
                validationResult.Errors.Select(x => $"{x.PropertyName}: {x.ErrorMessage}")
            );

            return TResult<User>.Failure(errors);
        }

        user.DateOfBirth = ParseDate(request.DateOfBirth);
        user.Gender = request.Gender;
        user.JoinedDate = ParseDate(request.JoinedDate);
        user.Role = request.Type;

        try
        {
            await userRepository.UpdateAsync(user);
            await userRepository.SaveChangesAsync();

            return TResult<User>.Success(user);
        }
        catch (DbUpdateConcurrencyException)
        {
            return TResult<User>.Failure("User was changed or deleted by another User.");
        }
    }

    public async Task<TResult<GetUserDetailResponse>> GetUserDetailAsync(Guid id)
    {
        var user = await userRepository.GetUserByIdAsync(id);

        if (user == null)
            return TResult<GetUserDetailResponse>.Failure("User not found.");

        var response = new GetUserDetailResponse
        {
            Id = user.Id,
            StaffCode = user.StaffCode,
            Username = user.Username,
            FirstName = user.FirstName,
            LastName = user.LastName,
            DateOfBirth = user.DateOfBirth.ToString("dd/MM/yyyy"),
            JoinedDate = user.JoinedDate.ToString("dd/MM/yyyy"),
            Type = user.Role,
            Gender = user.Gender,
            Location = user.Location
        };

        return TResult<GetUserDetailResponse>.Success(response);
    }

    // Additional Function
    private async Task<string> GenerateUserNameAsync(
        string firstName,
        string lastName)
    {
        firstName = RemoveDiacritics(firstName.Trim()).ToLowerInvariant();
        firstName = string.Concat(
            firstName
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
        );
        lastName = RemoveDiacritics(lastName.Trim()).ToLowerInvariant();

        var initials = string.Concat(
            lastName
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x[0])
        );

        var baseUserName = $"{firstName}{initials}";
        var count = await userRepository.CountUserContainUsernameAsync(baseUserName);

        return count == 0
            ? baseUserName
            : $"{baseUserName}{count}";
    }

    private static string RemoveDiacritics(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;
        var normalized = input.Normalize(NormalizationForm.FormD);
        var chars = normalized
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            .ToArray();

        return new string(chars)
            .Normalize(NormalizationForm.FormC)
            .Replace('đ', 'd')
            .Replace('Đ', 'D');
    }

    private string GetStaffCode(int userCount)
    {
        // Format SDxxxx, where xxxx is a zero-padded number starting from 0001
        var nextNumber = userCount + 1;

        if (nextNumber > 9999)
            throw new Exception("Staff code limit exceeded.");

        return $"SD{nextNumber:D4}";
    }
    private string GetPassword(string userName, string DateofBirth)
    {
        var parsedDob = ParseDate(DateofBirth);
        // format [username]@[DOB in ddMMyyyy], eg: binhnv@20011993
        return $"{userName}@{parsedDob:ddMMyyyy}";
    }
    private static DateTime ParseDate(string value)
    {
        return DateTime.ParseExact(
            value,
            new[] { "d/M/yyyy", "dd/M/yyyy", "d/MM/yyyy", "dd/MM/yyyy" },
            CultureInfo.InvariantCulture,
            DateTimeStyles.None
        );
       
    }
}
