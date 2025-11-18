import { create } from "zustand";
import { persist } from "zustand/middleware";

interface DocumentCounts {
  myDocuments: number;
  sharedWithMe: number;
  publicDocuments: number;
}

interface UIState {
  documentCounts: DocumentCounts;
  showCreateModal: boolean;
  showSharesModal: boolean;
  showUpdateModal: boolean;
  showLoader: boolean;
  setShowCreateModal: (showCreateModal: boolean) => void;
  setShowLoader: (showLoader: boolean) => void;
  setShowUpdateModal: (showCreateModal: boolean) => void;
  setShowSharesModal: (showSharesModal: boolean) => void;
  setDocumentCounts: (counts: Partial<DocumentCounts>) => void;
  clearData: () => void;
}

export const useUIStore = create<UIState>()(
  persist(
    (set) => ({
      documentCounts: {
        myDocuments: 0,
        sharedWithMe: 0,
        publicDocuments: 0,
      },
      showCreateModal: false,
      showSharesModal: false,
      showUpdateModal: false,
      showLoader: false,
      setShowLoader: (showLoader) =>
        set(() => ({
          showLoader,
        })),
      setShowUpdateModal: (showUpdateModal) =>
        set(() => ({
          showUpdateModal,
        })),
      setShowCreateModal: (showCreateModal) =>
        set(() => ({
          showCreateModal,
        })),
      setShowSharesModal: (showSharesModal) =>
        set(() => ({
          showSharesModal,
        })),
      setDocumentCounts: (counts) =>
        set((state) => ({
          documentCounts: { ...state.documentCounts, ...counts },
        })),
      clearData: () =>
        set(() => ({
          documentCounts: {
            myDocuments: 0,
            sharedWithMe: 0,
            publicDocuments: 0,
          },
          showCreateModal: false,
          showSharesModal: false,
        })),
    }),
    {
      name: "ui-storage",
    }
  )
);
