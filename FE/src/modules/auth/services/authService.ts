import api from "@/modules/core/lib/axiosConfig";
import type { LoginRequest, LoginResponse } from "../types/auth.types";
import type { ApiResponse } from "@/modules/core/types/api.types";

export const authService = {
  login: async (credentials: LoginRequest): Promise<LoginResponse> => {
    const { data } = await api.post<ApiResponse<LoginResponse>>(
      "/auth/login",
      credentials
    );

    if (!data.success || !data.data) {
      throw new Error(data.message || "Login failed");
    }

    return data.data;
  },

  logout: async (): Promise<Boolean> => {
    const { data } = await api.post<ApiResponse<void>>("/auth/logout");
    return data.success;
  },

  getCurrentUser: async () => {
    const { data } = await api.get("/auth/current");
    return data.data;
  },
};
