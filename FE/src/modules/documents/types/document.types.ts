export const permissions = ["Read", "Write"] as const;

export type Permission = (typeof permissions)[number];

export const documentAccessType = ["Public", "Private", "Restricted"] as const;

export type DocumentAccessType = (typeof documentAccessType)[number];

export interface DocumentDTO {
  id: string;
  title: string;
  description?: string;
  fileName: string;
  fileSizeBytes: number;
  contentType: string;
  ownerId: string;
  documentAccessType: DocumentAccessType;
  createdAt: string;
  updatedAt?: string;
  tags: string[];
  shares: DocumentShare[];
  fileContent: number[];
}

export interface DocumentShare {
  id: string;
  userId: string;
  permission: Permission;
}

export interface ShareDocumentDto {
  userId: string;
  permission: Permission;
}
export interface ServerShareDocumentDto {
  UserId: string;
  Permission: 0 | 1;
}

export interface DocumentUploadResponse {
  documentId: string;
}

export interface CreateDocumentData {
  title: string;
  description?: string;
  file: File;
  tags: string[];
  documentAccessType: DocumentAccessType;
}

export interface UpdateDocumentData {
  title: string;
  description?: string;
  tags: string[];
  documentAccessType: DocumentAccessType;
  sharesWith?: ShareDocumentDto[];
  file?: File;
}

export interface ShareDocumentRequest {
  sharesWith: ShareDocumentDto[];
}

export interface UpdatePermissionRequest {
  permission: Permission;
}

export interface UpdateAccessTypeRequest {
  documentAccessType: DocumentAccessType;
}

export interface DownloadDocumentResponse {
  fileContent: Blob;
  fileName: string;
  contentType: string;
}
