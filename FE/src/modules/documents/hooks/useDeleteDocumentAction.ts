import { useNotifications } from "@/modules/core/hooks/useNotifications";
import { useDeleteDocument } from "./useDocumentMutations";
import { useUIStore } from "../states/uiStore";

export const useDeleteDocumentAction = () => {
  const { success, error } = useNotifications();
  const { setShowLoader } = useUIStore();
  const deleteDocument = useDeleteDocument({
    onSuccess: () => {
      success("", "Document deleted successfully");
      setShowLoader(false);
    },
    onError: (_error: Error) => {
      error("Error", _error.message || "Failed to delete document");
      setShowLoader(false);
    },
  });

  const handleDelete = (documentId: string, documentTitle: string) => {
    if (confirm(`Are you sure you want to delete "${documentTitle}"?`)) {
      if (!documentId) {
        error("Error", "Document id is required.");
        return;
      }
      setShowLoader(true);
      deleteDocument.mutate(documentId);
    }
  };

  return {
    handleDelete,
    isDeleting: deleteDocument.isPending,
    error: deleteDocument.error,
    isError: deleteDocument.isError,
  };
};
