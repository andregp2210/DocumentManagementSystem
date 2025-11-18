import api from "@/modules/core/lib/axiosConfig";
import type { DocumentShare } from "../types/document.types";
import type { ApiResponse } from "@/modules/core/types/api.types";

export const documentShareService = {
  /**
   * GET /api/v1/DocumentShare/document/{documentId}
   * Get shares document by document ID
   */
  getById: async (documentId: string): Promise<DocumentShare[]> => {
    const { data: response } = await api.get<ApiResponse<DocumentShare[]>>(
      `/DocumentShare/document/${documentId}`
    );

    if (!response.success || !response.data) {
      throw new Error(response.message || "Document shares not found");
    }

    return response.data;
  },
};
