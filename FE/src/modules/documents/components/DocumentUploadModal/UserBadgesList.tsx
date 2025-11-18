import { permissions, type Permission } from "../../types/document.types";
import { Badge } from "@/modules/core/components/ui/badge";
import type { UserDto } from "@/modules/auth/types/auth.types";

type Props = {
  addUser: (userId: string, permission: Permission) => void;
  disabled: boolean;
  usersList: Omit<UserDto, "email" | "role">[];
};

export const UserBadgesList = ({ usersList, addUser, disabled }: Props) => {
  const handleSelect = (user: { id: string; name: string }) => {
    addUser(user.id, permissions[0]);
  };

  return (
    <div className="space-x-3 cursor-pointer">
      {usersList.map((user) => (
        <Badge
          key={user.id}
          variant="secondary"
          className="gap-1"
          onClick={disabled ? () => {} : () => handleSelect(user)}
        >
          {user.name}
        </Badge>
      ))}
    </div>
  );
};
