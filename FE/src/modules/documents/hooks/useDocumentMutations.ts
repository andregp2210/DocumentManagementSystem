import {
  useMutation,
  useQueryClient,
  type UseMutationOptions,
} from "@tanstack/react-query";
import { documentService } from "../services/documentService";
import { documentKeys } from "./useDocuments";
import type {
  CreateDocumentData,
  UpdateDocumentData,
  ShareDocumentRequest,
  UpdatePermissionRequest,
  UpdateAccessTypeRequest,
  DocumentUploadResponse,
} from "../types/document.types";

/**
 * Hook to create a new document
 */
export function useCreateDocument(
  options?: Omit<
    UseMutationOptions<DocumentUploadResponse, Error, CreateDocumentData>,
    "mutationFn"
  >
) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: documentService.create,
    onSuccess: (...args) => {
      queryClient.invalidateQueries({
        queryKey: documentKeys.lists(),
        exact: false,
        refetchType: "active",
      });

      options?.onSuccess?.(...args);
    },
    onError: (err, ...args) => {
      options?.onError?.(err, ...args);
    },
  });
}
/**
 * Hook to update a document
 */
export function useUpdateDocument(
  options?: Omit<
    UseMutationOptions<void, Error, { id: string; data: UpdateDocumentData }>,
    "mutationFn"
  >
) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: UpdateDocumentData }) =>
      documentService.update(id, data),
    onSuccess: (returnData, variables, ...rest) => {
      queryClient.invalidateQueries({
        queryKey: documentKeys.detail(variables.id),
      });
      queryClient.invalidateQueries({ queryKey: documentKeys.lists() });
      queryClient.invalidateQueries({ queryKey: documentKeys.sharedWithMe() });

      options?.onSuccess?.(returnData, variables, ...rest);
    },
    onError: (...args) => {
      options?.onError?.(...args);
    },
  });
}
/**
 * Hook to delete a document
 */
export function useDeleteDocument(
  options?: Omit<UseMutationOptions<void, Error, string>, "mutationFn">
) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: documentService.delete,
    onSuccess: (data, documentId, ...rest) => {
      queryClient.removeQueries({ queryKey: documentKeys.detail(documentId) });
      queryClient.invalidateQueries({
        queryKey: documentKeys.lists(),
        exact: false, // Invalida todas las queries que empiecen con esta key
        refetchType: "active", // Solo refetch si hay componentes observando
      });
      queryClient.invalidateQueries({ queryKey: documentKeys.sharedWithMe() });

      options?.onSuccess?.(data, documentId, ...rest);
    },
    onError: (...args) => {
      options?.onError?.(...args);
    },
  });
}
/**
 * Hook to share a document with a user
 */
export function useShareDocument(
  options?: Omit<
    UseMutationOptions<
      void,
      Error,
      { documentId: string; request: ShareDocumentRequest }
    >,
    "mutationFn"
  >
) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      documentId,
      request,
    }: {
      documentId: string;
      request: ShareDocumentRequest;
    }) => documentService.share(documentId, request),
    onSuccess: (data, variables, ...rest) => {
      // Invalidate the specific document
      queryClient.invalidateQueries({
        queryKey: documentKeys.detail(variables.documentId),
      });

      options?.onSuccess?.(data, variables, ...rest);
    },
    onError: (...args) => {
      options?.onError?.(...args);
    },
  });
}
/**
 * Hook to update share permission
 */
export function useUpdateSharePermission(
  options?: Omit<
    UseMutationOptions<
      void,
      Error,
      { documentId: string; userId: string; request: UpdatePermissionRequest }
    >,
    "mutationFn"
  >
) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      documentId,
      userId,
      request,
    }: {
      documentId: string;
      userId: string;
      request: UpdatePermissionRequest;
    }) => documentService.updateSharePermission(documentId, userId, request),
    onSuccess: (data, variables, ...rest) => {
      queryClient.invalidateQueries({
        queryKey: documentKeys.detail(variables.documentId),
      });

      options?.onSuccess?.(data, variables, ...rest);
    },
    onError: (...args) => {
      options?.onError?.(...args);
    },
  });
}
/**
 * Hook to revoke document access
 */
export function useRevokeAccess(
  options?: Omit<
    UseMutationOptions<void, Error, { documentId: string; userId: string }>,
    "mutationFn"
  >
) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      documentId,
      userId,
    }: {
      documentId: string;
      userId: string;
    }) => documentService.revokeAccess(documentId, userId),
    onSuccess: (data, variables, ...rest) => {
      queryClient.invalidateQueries({
        queryKey: documentKeys.detail(variables.documentId),
      });

      options?.onSuccess?.(data, variables, ...rest);
    },
    onError: (...args) => {
      options?.onError?.(...args);
    },
  });
}
/**
 * Hook to update document access type
 */
export function useUpdateAccessType(
  options?: Omit<
    UseMutationOptions<
      void,
      Error,
      { documentId: string; request: UpdateAccessTypeRequest }
    >,
    "mutationFn"
  >
) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      documentId,
      request,
    }: {
      documentId: string;
      request: UpdateAccessTypeRequest;
    }) => documentService.updateAccessType(documentId, request),
    onSuccess: (data, variables, ...rest) => {
      queryClient.invalidateQueries({
        queryKey: documentKeys.detail(variables.documentId),
      });
      queryClient.invalidateQueries({ queryKey: documentKeys.lists() });
      queryClient.invalidateQueries({ queryKey: documentKeys.public() });

      options?.onSuccess?.(data, variables, ...rest);
    },
    onError: (...args) => {
      options?.onError?.(...args);
    },
  });
}
/**
 * Hook to download a document
 * Note: This doesn't use React Query's cache, it triggers a direct download
 */
export function useDownloadDocument(
  options?: Omit<
    UseMutationOptions<void, Error, { documentId: string; fileName: string }>,
    "mutationFn"
  >
) {
  return useMutation({
    mutationFn: ({ documentId, fileName }) =>
      documentService.download(documentId, fileName),
    ...options,
  });
}
