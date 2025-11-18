// useDocumentUploadLogic.ts
import { useNotifications } from "@/modules/core/hooks/useNotifications";
import { useCreateDocument } from "../hooks";
import { useUIStore } from "../states/uiStore";
import { useDocumentStore } from "../states/documentStore";
import type { CreateDocumentFormData } from "../schemas/createDocumentSchema";

export function useDocumentUploadLogic(resetForm: any) {
  const { success, error } = useNotifications();
  const { setShowCreateModal, setShowLoader } = useUIStore();
  const { clearData } = useDocumentStore();

  const uploadMutation = useCreateDocument({
    onSuccess: () => {
      success("Success", "Document uploaded successfully");
      clearData();
      handleClose();
      resetForm();
      setShowLoader(false);
    },
    onError: () => {
      setShowLoader(false);
    },
  });

  const handleClose = () => {
    clearData();
    setShowCreateModal(false);
  };

  const buildPayload = (
    data: CreateDocumentFormData,
    file: File | undefined
  ) => ({
    title: data.title,
    description: data.description || undefined,
    file: file!,
    tags: data.tags,
    documentAccessType: data.documentAccessType,
  });

  const submit = (data: CreateDocumentFormData, file: File | undefined) => {
    if (!file) {
      error("Error", "Please select a file");
      return;
    }
    const payload = buildPayload(data, file);
    setShowLoader(true);

    uploadMutation.mutate(payload);
  };

  return {
    uploadMutation,
    submit,
    handleClose,
  };
}
