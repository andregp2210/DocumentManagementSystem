import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from "@/modules/core/components/ui/dropdown-menu";
import {
  Avatar,
  AvatarFallback,
  AvatarImage,
} from "@/modules/core/components/ui/avatar";
import { useAuthStore } from "@/modules/auth/states/authStore";
import { authService } from "@/modules/auth/services/authService";
import { toast } from "sonner";

const SystemLogo = () => {
  return (
    <div className="flex items-center gap-3">
      <div className="bg-primary text-primary-foreground p-2 rounded-lg">
        {/* Document icon */}
        <svg className="w-6 h-6" fill="currentColor" viewBox="0 0 24 24">
          <path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z" />
          <polyline points="14 2 14 8 20 8" />
        </svg>
      </div>
      <div>
        <h1 className="text-lg font-bold text-foreground">DocManage</h1>
        <p className="text-xs text-muted-foreground">
          Document Management System
        </p>
      </div>
    </div>
  );
};

const UserGreetings = () => {
  const { name } = useAuthStore((state) => state.user) || {};
  return (
    <div className="hidden md:block">
      <p className="text-sm text-muted-foreground">Welcome back,</p>
      <p className="text-sm font-medium text-foreground">{name}</p>
    </div>
  );
};

const UserDropDown = () => {
  const clearAuth = useAuthStore((state) => state.clearAuth);
  const handleLogOut = async () => {
    try {
      const success = await authService.logout();
      if (success) {
        clearAuth();
      }
    } catch (err) {
      const errorMessage =
        err instanceof Error
          ? err.message
          : "An error occurred during login. Please try again.";
      toast("Error Title", {
        description: errorMessage,
      });
    }
  };
  return (
    <DropdownMenu>
      <DropdownMenuTrigger asChild>
        <button className="relative cursor-pointer">
          <Avatar className="h-10 w-10">
            <AvatarImage src="https://api.dicebear.com/7.x/avataaars/svg?seed=John" />
            <AvatarFallback>JD</AvatarFallback>
          </Avatar>
        </button>
      </DropdownMenuTrigger>
      <DropdownMenuContent align="end" className="w-48">
        <DropdownMenuItem
          className="cursor-pointer text-destructive"
          onClick={() => handleLogOut()}
        >
          <svg
            className="w-4 h-4 mr-2"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth={2}
              d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1"
            />
          </svg>
          <span>Logout</span>
        </DropdownMenuItem>
      </DropdownMenuContent>
    </DropdownMenu>
  );
};

export const Header = () => {
  return (
    <header className="border-b border-border bg-card">
      <div className="container mx-auto px-4 md:px-8 py-4 max-w-7xl">
        <div className="flex items-center justify-between">
          <SystemLogo />

          <div className="flex items-center gap-6">
            <UserGreetings />
            <UserDropDown />
          </div>
        </div>
      </div>
    </header>
  );
};
