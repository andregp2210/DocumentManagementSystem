import { toast } from "sonner";

export function useNotifications() {
  const success = (title: string, description?: string) =>
    toast.success(title, { description });

  const error = (title: string, description?: string) =>
    toast.error(title, { description });

  const warning = (title: string, description?: string) =>
    toast.warning(title, { description });

  const info = (title: string, description?: string) =>
    toast.message(title, { description });

  const loading = (title: string, description?: string) =>
    toast.loading(title, { description });

  const update = (
    id: string | number,
    type: "success" | "error" | "warning" | "info",
    title: string,
    description?: string
  ) => {
    const base = { id, description };

    switch (type) {
      case "success":
        return toast.success(title, base);
      case "error":
        return toast.error(title, base);
      case "warning":
        return toast.warning(title, base);
      case "info":
        return toast.message(title, base);
    }
  };

  return {
    success,
    error,
    warning,
    info,
    loading,
    update,
  };
}
