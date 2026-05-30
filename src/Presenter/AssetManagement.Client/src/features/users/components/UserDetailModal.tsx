import { DetailModal } from "@/shared/components/DetailModal";
import { userDetailFields } from "../constants/userDetailFields";
import type { User } from "../types/user.types";

type Props = {
  user: User | null;
  open: boolean;
  onClose: () => void;
};

export function UserDetailModal({ user, open, onClose }: Props) {
  return (
    <DetailModal
      title="Detailed User Information"
      open={open}
      data={user}
      fields={userDetailFields}
      onClose={onClose}
    />
  );
}
