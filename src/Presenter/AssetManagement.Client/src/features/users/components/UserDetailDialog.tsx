import type { User } from "../types/user.types";
import { DetailDialog } from "@/shared/components/DetailDialog";
import { userDetailFields } from "../constants/userDetailFields";

type UserDetailDialogProps = {
  user: User | null;
  open: boolean;
  onClose: () => void;
  onCloseComplete?: () => void;
  isLoading?: boolean;
  error?: Error | null;
};

export function UserDetailDialog({
  user,
  open,
  onClose,
  onCloseComplete,
  isLoading,
  error,
}: Readonly<UserDetailDialogProps>) {
  return (
    <DetailDialog
      title="Detailed User Information"
      open={open}
      data={user}
      isLoading={isLoading}
      error={error}
      fields={userDetailFields}
      onClose={onClose}
      onCloseComplete={onCloseComplete}
    />
  );
}
