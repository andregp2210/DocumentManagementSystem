import { create } from "zustand";
import { persist } from "zustand/middleware";
import type {
  DocumentDTO,
  Permission,
  ShareDocumentDto,
} from "../types/document.types";

interface DocumentState {
  selectedDocumentPermission: Permission | null;
  selectedDocumentShares: ShareDocumentDto[] | null;
  selectedDocumentId: string | null;
  document: DocumentDTO | null;
  setDocument: (document: DocumentDTO) => void;
  clearData: () => void;
  setSelectedDocumentPermission: (permission: Permission) => void;
  setSelectedDocumentShares: (shareWith: ShareDocumentDto[]) => void;
  setSelectedDocumentId: (documentId: string) => void;
}

export const useDocumentStore = create<DocumentState>()(
  persist(
    (set) => ({
      document: null,
      selectedDocumentPermission: null,
      selectedDocumentShares: null,
      selectedDocumentId: null,
      setDocument: (document) =>
        set(() => ({
          document: document,
        })),
      setSelectedDocumentPermission: (permission) =>
        set(() => ({
          selectedDocumentPermission: permission,
        })),
      setSelectedDocumentId: (documentId) =>
        set(() => ({
          selectedDocumentId: documentId,
        })),
      setSelectedDocumentShares: (shareWith) =>
        set(() => ({
          selectedDocumentShares: shareWith,
        })),
      clearData: () =>
        set(() => ({
          document: null,
          selectedDocumentPermission: null,
          selectedDocumentShares: null,
          selectedDocumentId: null,
        })),
    }),
    {
      name: "document-storage",
    }
  )
);
