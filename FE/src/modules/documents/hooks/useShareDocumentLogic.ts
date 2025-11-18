import { useNotifications } from "@/modules/core/hooks/useNotifications";
import { useShareDocument } from ".";
import { useUIStore } from "../states/uiStore";
import type { ShareDocumentFormData } from "../schemas/shareDocumentSchema";

export function useShareDocumentLogic(resetForm: any) {
  const { success, error } = useNotifications();
  const { setShowSharesModal, setShowLoader } = useUIStore();

  const shareMutation = useShareDocument({
    onSuccess: () => {
      success("Success", "Document successfully shared");
      resetForm();
      handleClose();
      setShowLoader(false);
    },
    onError: () => {
      setShowLoader(false);
    },
  });

  const handleClose = () => {
    setShowSharesModal(false);
  };

  const submit = (documentId: string, data: ShareDocumentFormData) => {
    if (!documentId) {
      error("Error", "Document ID is required");
      return;
    }
    setShowLoader(true);
    shareMutation.mutate({ documentId, request: data });
  };

  return {
    shareMutation,
    submit,
    handleClose,
  };
}
