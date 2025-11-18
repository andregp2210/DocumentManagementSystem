import { useNotifications } from "@/modules/core/hooks/useNotifications";
import { useDownloadDocument } from "./useDocumentMutations";
import { useUIStore } from "../states/uiStore";

export const useDownloadDocumentAction = () => {
  const { success, error } = useNotifications();
  const { setShowLoader } = useUIStore();

  const downloadDocument = useDownloadDocument({
    onSuccess: () => {
      success("", "Document deleted successfully");
      setShowLoader(false);
    },
    onError: (_error: Error) => {
      error("Error", _error.message || "Failed to delete document");
      setShowLoader(false);
    },
  });

  const handleDownload = (documentId: string, fileName: string) => {
    if (!documentId) {
      error("Error", "Document id is required.");
      return;
    }
    setShowLoader(true);
    downloadDocument.mutate({ documentId, fileName });
  };

  return {
    handleDownload,
    isDownloading: downloadDocument.isPending,
    error: downloadDocument.error,
    isError: downloadDocument.isError,
  };
};
