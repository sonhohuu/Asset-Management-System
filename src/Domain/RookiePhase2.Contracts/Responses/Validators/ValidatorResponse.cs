namespace RookiePhase2.Contracts.Responses.Validators;

public class ValidatorResponse
{
    public bool IsSuccess { get; set; }
    public Dictionary<string, List<string>> Errors { get; set; }
}