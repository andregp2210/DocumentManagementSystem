import { Navigate, Outlet } from "react-router-dom";
import { useAuthStore } from "@/modules/auth/states/authStore";
import { ROUTES } from "./routes.config";

export const ProtectedRoute = () => {
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated());

  if (!isAuthenticated) {
    return <Navigate to={ROUTES.LOGIN} replace />;
  }

  return <Outlet />;
};
