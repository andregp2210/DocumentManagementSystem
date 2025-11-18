import { useQuery, type UseQueryOptions } from "@tanstack/react-query";
import type { DocumentShare } from "../types/document.types";
import { documentShareService } from "../services/documentSharesService";

export const documentShareKeys = {
  all: ["documentShares"] as const,
  details: () => [...documentShareKeys.all, "detail"] as const,
  detail: (id: string) => [...documentShareKeys.details(), id] as const,
};

export function useSharesDocument(
  id: string,
  options?: Omit<
    UseQueryOptions<DocumentShare[], Error>,
    "queryKey" | "queryFn"
  >
) {
  return useQuery({
    queryKey: documentShareKeys.detail(id),
    queryFn: () => documentShareService.getById(id),
    enabled: !!id,
    ...options,
  });
}
