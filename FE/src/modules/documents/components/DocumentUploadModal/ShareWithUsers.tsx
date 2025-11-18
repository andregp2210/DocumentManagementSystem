import { Button } from "@/modules/core/components/ui/button";
import { X } from "lucide-react";
import type { ShareDocumentDto, Permission } from "../../types/document.types";
import type { UserDto } from "@/modules/auth/types/auth.types";
import { UserBadgesList } from "./UserBadgesList";
import { getUserNameFromUserId } from "../../utils/commons";
import { useState } from "react";

type UserItem = Omit<UserDto, "email" | "role">;

export const mockedUsers: UserItem[] = [
  {
    id: "a1b2c3d4-e5f6-4a5b-8c9d-0e1f2a3b4c5d",
    name: "Admin User",
  },
  {
    id: "b2c3d4e5-f6a7-4b5c-9d0e-1f2a3b4c5d6e",
    name: "Manager User",
  },
  {
    id: "c3d4e5f6-a7b8-4c5d-0e1f-2a3b4c5d6e7f",
    name: "Contributor User",
  },
  {
    id: "d4e5f6a7-b8c9-4d5e-1f2a-3b4c5d6e7f8a",
    name: "Viewer User",
  },
];

interface ShareWithUsersProps {
  users: ShareDocumentDto[];
  onUsersChange: (users: ShareDocumentDto[]) => void;
  disabled: boolean;
}

export function ShareWithUsers({
  users,
  onUsersChange,
  disabled,
}: ShareWithUsersProps) {
  const [usersList, setUsersList] = useState(mockedUsers);

  const updatePermission = (userId: string, permission: Permission) => {
    onUsersChange(
      users.map((u) => (u.userId === userId ? { ...u, permission } : u))
    );
  };

  const addUser = (userId: string, permission: Permission) => {
    onUsersChange([...users, { userId, permission }]);
    setUsersList(usersList.filter((u) => u.id !== userId));
  };

  const removeUser = (userId: string) => {
    onUsersChange(users.filter((u) => u.userId !== userId));
    const userName = mockedUsers.find((u) => u.id === userId)?.name;
    setUsersList([...usersList, { id: userId, name: userName || "" }]);
  };

  return (
    <div className="space-y-3 p-4 rounded-lg border-2">
      <div className="flex items-center justify-between">
        <label className="text-sm font-medium">Share With Users</label>
        {users.length === 0 && (
          <span className="text-xs text-destructive">
            At least one user required
          </span>
        )}
      </div>

      <UserBadgesList
        usersList={usersList}
        addUser={addUser}
        disabled={disabled}
      />

      {users.length > 0 && (
        <div className="space-y-2">
          {users.map((user) => (
            <div
              key={user.userId}
              className="flex items-center justify-between p-2 bg-background rounded border text-sm"
            >
              <span className="text-sm">
                {getUserNameFromUserId(user.userId)}
              </span>
              <div className="flex items-center gap-2">
                <select
                  value={user.permission}
                  onChange={(e) =>
                    updatePermission(user.userId, e.target.value as Permission)
                  }
                  className="text-xs bg-background border rounded px-2 py-1"
                  disabled={disabled}
                >
                  <option value="Read">Read</option>
                  <option value="Write">Write</option>
                </select>
                <Button
                  type="button"
                  variant="ghost"
                  size="sm"
                  disabled={disabled}
                  onClick={() => removeUser(user.userId)}
                  className="h-6 w-6 p-0 text-destructive hover:text-destructive/80"
                >
                  <X className="h-4 w-4" />
                </Button>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
