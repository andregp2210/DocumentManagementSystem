// Query hooks
export {
  useDocuments,
  useDocument,
  useSharedWithMe,
  usePublicDocuments,
  documentKeys,
} from "./useDocuments";

// Mutation hooks
export {
  useCreateDocument,
  useUpdateDocument,
  useDeleteDocument,
  useShareDocument,
  useUpdateSharePermission,
  useRevokeAccess,
  useUpdateAccessType,
  useDownloadDocument,
} from "./useDocumentMutations";
