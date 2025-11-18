import { useNotifications } from "@/modules/core/hooks/useNotifications";
import { useDocument } from "./useDocuments";
import { useEffect, useState } from "react";
import { useUIStore } from "../states/uiStore";
import { useDocumentStore } from "../states/documentStore";
import {
  permissions,
  type DocumentDTO,
  type Permission,
} from "../types/document.types";
import { useAuthStore } from "@/modules/auth/states/authStore";

export const useGetDocumentAction = () => {
  const [documentId, setDocumentId] = useState<string>("");
  const { error } = useNotifications();
  const documentQuery = useDocument(documentId);
  const { setShowUpdateModal } = useUIStore();
  const { setDocument, setSelectedDocumentPermission, document } =
    useDocumentStore();
  const { user } = useAuthStore();

  const handleView = (docId: string) => {
    if (!docId) return;
    if (docId === documentId) {
      if (!document) {
        saveDataInStore();
        return;
      }
      setShowUpdateModal(true);
      return;
    }
    setDocumentId(docId);
  };

  useEffect(() => {
    if (documentQuery.error) {
      error("Error", documentQuery.error.message || "Failed to fetch document");
    }
  }, [documentQuery.error]);

  const getDocumentPermission = (document: DocumentDTO): Permission => {
    if (document.ownerId === user?.id) return permissions[1];

    let result = permissions[0] as Permission;
    document.shares.forEach((share) => {
      if (share.userId === user?.id) {
        result = share.permission;
      }
    });

    return result;
  };

  const saveDataInStore = () => {
    if (documentQuery.data && !documentQuery.isError) {
      setDocument(documentQuery.data);
      setSelectedDocumentPermission(getDocumentPermission(documentQuery.data));
      setShowUpdateModal(true);
    }
  };

  useEffect(() => {
    saveDataInStore();
  }, [documentQuery.data]);

  return {
    handleGetInfo: handleView,
    isLoading: documentQuery.isFetching,
    error: documentQuery.error,
    isError: documentQuery.isError,
  };
};
