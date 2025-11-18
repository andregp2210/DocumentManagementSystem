import { useAuthStore } from "@/modules/auth/states/authStore";
import { useUIStore } from "@/modules/documents/states/uiStore";
import axios from "axios";
import { useNotifications } from "../hooks/useNotifications";

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
  headers: {
    "Content-Type": "application/json",
  },
});

api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem("token");
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      useUIStore.getState().clearData();
      useAuthStore.getState().clearAuth();
      localStorage.removeItem("token");
    }
    if (!error.response.data.success) {
      const errors = error.response.data.errors;
      const { error: showError } = useNotifications();
      errors.forEach((error: string) => {
        showError("Error", error);
      });
    }
    return Promise.reject(error);
  }
);

export default api;
