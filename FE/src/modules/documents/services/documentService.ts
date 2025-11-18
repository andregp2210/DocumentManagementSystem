import api from "@/modules/core/lib/axiosConfig";
import type {
  DocumentDTO,
  CreateDocumentData,
  UpdateDocumentData,
  ShareDocumentRequest,
  UpdatePermissionRequest,
  UpdateAccessTypeRequest,
  DocumentUploadResponse,
} from "../types/document.types";
import type { ApiResponse } from "@/modules/core/types/api.types";

export const documentService = {
  /**
   * POST /api/v1/document
   * Upload a new document with multipart/form-data
   */
  create: async (data: CreateDocumentData): Promise<DocumentUploadResponse> => {
    const formData = new FormData();
    formData.append("Title", data.title);

    if (data.description) {
      formData.append("Description", data.description);
    }

    formData.append("File", data.file);
    formData.append("DocumentAccessType", data.documentAccessType.toString());

    // Add tags
    data.tags.forEach((tag) => {
      formData.append("Tags", tag);
    });

    const { data: response } = await api.post<
      ApiResponse<DocumentUploadResponse>
    >("/document", formData, {
      headers: {
        "Content-Type": "multipart/form-data",
      },
    });
    if (!response.success || !response.data) {
      throw new Error(response.message || "Failed to upload document");
    }

    return response.data;
  },

  /**
   * GET /api/v1/document
   * Get all documents for current user
   */
  getUserDocuments: async (): Promise<DocumentDTO[]> => {
    const { data: response } = await api.get<ApiResponse<DocumentDTO[]>>(
      "/document"
    );

    if (!response.success || !response.data) {
      throw new Error(response.message || "Failed to fetch documents");
    }

    return response.data;
  },

  /**
   * GET /api/v1/document/{id}
   * Get document by ID
   */
  getById: async (id: string): Promise<DocumentDTO> => {
    const { data: response } = await api.get<ApiResponse<DocumentDTO>>(
      `/document/${id}`
    );

    if (!response.success || !response.data) {
      throw new Error(response.message || "Document not found");
    }

    return response.data;
  },

  /**
   * PUT /api/v1/document/{id}
   * Update document (metadata, tags, shares, optionally file)
   */
  update: async (id: string, data: UpdateDocumentData): Promise<void> => {
    const formData = new FormData();
    formData.append("Title", data.title);

    if (data.description) {
      formData.append("Description", data.description);
    }

    formData.append("DocumentAccessType", data.documentAccessType.toString());

    // Add tags
    data.tags.forEach((tag) => {
      formData.append("Tags", tag);
    });

    // Add shares if any
    if (data.sharesWith && data.sharesWith.length > 0) {
      formData.append("SharesWithJson", JSON.stringify(data.sharesWith));
    }

    // Add file if replacing
    if (data.file) {
      formData.append("File", data.file);
    }

    const { data: response } = await api.put<ApiResponse<void>>(
      `/document/${id}`,
      formData,
      {
        headers: {
          "Content-Type": "multipart/form-data",
        },
      }
    );

    if (!response.success) {
      throw new Error(response.message || "Failed to update document");
    }
  },

  /**
   * DELETE /api/v1/document/{id}
   * Delete document
   */
  delete: async (id: string): Promise<void> => {
    const { data: response } = await api.delete<ApiResponse<void>>(
      `/document/${id}`
    );

    if (!response.success) {
      throw new Error(response.message || "Failed to delete document");
    }
  },

  /**
   * POST /api/v1/document/{id}/share
   * Share document with a user
   */
  share: async (
    documentId: string,
    request: ShareDocumentRequest
  ): Promise<void> => {
    const { data: response } = await api.post<ApiResponse<void>>(
      `/document/${documentId}/share`,
      request
    );

    if (!response.success) {
      throw new Error(response.message || "Failed to share document");
    }
  },

  /**
   * PUT /api/v1/document/{id}/update/{userId}/permission
   * Update share permission for a user
   */
  updateSharePermission: async (
    documentId: string,
    userId: string,
    request: UpdatePermissionRequest
  ): Promise<void> => {
    const { data: response } = await api.put<ApiResponse<void>>(
      `/document/${documentId}/update/${userId}/permission`,
      request
    );

    if (!response.success) {
      throw new Error(response.message || "Failed to update permission");
    }
  },

  /**
   * DELETE /api/v1/document/{id}/share/{userId}
   * Revoke document access from a user
   */
  revokeAccess: async (documentId: string, userId: string): Promise<void> => {
    const { data: response } = await api.delete<ApiResponse<void>>(
      `/document/${documentId}/share/${userId}`
    );

    if (!response.success) {
      throw new Error(response.message || "Failed to revoke access");
    }
  },

  /**
   * PATCH /api/v1/document/{id}/access-type
   * Update document access type (Public/Private/Restricted)
   */
  updateAccessType: async (
    documentId: string,
    request: UpdateAccessTypeRequest
  ): Promise<void> => {
    const { data: response } = await api.patch<ApiResponse<void>>(
      `/document/${documentId}/access-type`,
      request
    );

    if (!response.success) {
      throw new Error(response.message || "Failed to update access type");
    }
  },

  /**
   * GET /api/v1/document/{id}/download
   * Download document file
   */
  download: async (documentId: string, fileName: string): Promise<void> => {
    try {
      const response = await api.get(`/document/${documentId}/download`, {
        responseType: "blob",
      });
      if (!(response.data instanceof Blob)) {
        throw new Error("Invalid file received from server");
      }
      // Create blob link to download
      const url = window.URL.createObjectURL(new Blob([response.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", fileName);
      document.body.appendChild(link);
      link.click();
      link.remove();
      window.URL.revokeObjectURL(url);
    } catch (error) {
      throw error;
    }
  },

  /**
   * GET /api/v1/document/shared-with-me
   * Get documents shared with current user
   */
  getSharedWithMe: async (): Promise<DocumentDTO[]> => {
    const { data: response } = await api.get<ApiResponse<DocumentDTO[]>>(
      "/document/shared-with-me"
    );

    if (!response.success || !response.data) {
      throw new Error(response.message || "Failed to fetch shared documents");
    }

    return response.data;
  },

  /**
   * GET /api/v1/document/public
   * Get all public documents
   */
  getPublicDocuments: async (): Promise<DocumentDTO[]> => {
    const { data: response } = await api.get<ApiResponse<DocumentDTO[]>>(
      "/document/public"
    );

    if (!response.success || !response.data) {
      throw new Error(response.message || "Failed to fetch public documents");
    }

    return response.data;
  },
};
