// useUpdateDocumentLogic.ts
import { useNotifications } from "@/modules/core/hooks/useNotifications";
import { useUIStore } from "../states/uiStore";
import { useDocumentStore } from "../states/documentStore";
import { useUpdateDocument } from "./useDocumentMutations";
import type { UpdateDocumentFormData } from "../schemas/updateDocumentSchema";

type UpdateDocumentFormDataWithId = UpdateDocumentFormData & {
  id: string;
};

export function useUpdateDocumentLogic(reset: any) {
  const { success, error } = useNotifications();
  const { setShowUpdateModal, setShowLoader } = useUIStore();
  const { clearData } = useDocumentStore();

  const updateMutation = useUpdateDocument({
    onSuccess: () => {
      success("Success", "Document updated successfully");
      handleClose();
      reset();
      setShowLoader(false);
    },
    onError: () => {
      setShowLoader(false);
      error("Error", "There was a problem updating the document");
    },
  });

  const handleClose = () => {
    clearData();
    setShowUpdateModal(false);
  };

  const buildPayload = (data: UpdateDocumentFormData) => ({
    title: data.title,
    description: data.description || undefined,
    file: data.file || undefined,
    tags: data.tags,
    documentAccessType: data.documentAccessType,
  });

  const submit = (data: UpdateDocumentFormDataWithId) => {
    const formData = buildPayload(data);
    setShowLoader(true);
    updateMutation.mutate({
      id: data.id,
      data: formData,
    });
  };

  return {
    updateMutation,
    submit,
    handleClose,
  };
}
