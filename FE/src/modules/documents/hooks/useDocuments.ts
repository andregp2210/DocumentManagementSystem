import { useQuery, type UseQueryOptions } from "@tanstack/react-query";
import { documentService } from "../services/documentService";
import type { DocumentDTO } from "../types/document.types";

export const documentKeys = {
  all: ["documents"] as const,
  lists: () => [...documentKeys.all, "list"] as const,
  list: (filters?: string) => [...documentKeys.lists(), filters] as const,
  details: () => [...documentKeys.all, "detail"] as const,
  detail: (id: string) => [...documentKeys.details(), id] as const,
  sharedWithMe: () => [...documentKeys.all, "shared-with-me"] as const,
  public: () => [...documentKeys.all, "public"] as const,
};

export function useDocuments(
  options?: Omit<UseQueryOptions<DocumentDTO[], Error>, "queryKey" | "queryFn">
) {
  return useQuery({
    queryKey: documentKeys.lists(),
    queryFn: documentService.getUserDocuments,
    refetchOnReconnect: true,
    ...options,
  });
}

export function useDocument(
  id: string,
  options?: Omit<UseQueryOptions<DocumentDTO, Error>, "queryKey" | "queryFn">
) {
  return useQuery({
    queryKey: documentKeys.detail(id),
    queryFn: () => documentService.getById(id),
    enabled: !!id,
    ...options,
  });
}

export function useSharedWithMe(
  options?: Omit<UseQueryOptions<DocumentDTO[], Error>, "queryKey" | "queryFn">
) {
  return useQuery({
    queryKey: documentKeys.sharedWithMe(),
    queryFn: documentService.getSharedWithMe,
    ...options,
  });
}

export function usePublicDocuments(
  options?: Omit<UseQueryOptions<DocumentDTO[], Error>, "queryKey" | "queryFn">
) {
  return useQuery({
    queryKey: documentKeys.public(),
    queryFn: documentService.getPublicDocuments,
    ...options,
  });
}
