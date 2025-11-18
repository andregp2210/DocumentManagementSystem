import { useState } from "react";
import { Badge } from "@/modules/core/components/ui/badge";

import { ActionMenu } from "./DocumentUploadModal/DocumentTableActions/ActionMenu";
import type { DocumentDTO } from "../types/document.types";
import { getUserNameFromUserId } from "../utils/commons";
import { useAuthStore } from "@/modules/auth/states/authStore";
import { LoadingSpinner } from "@/modules/core/components/common/LoadingSpinner";

const accessTypeColors: Record<string, string> = {
  public:
    "bg-green-100 text-green-800 dark:bg-green-900/30 dark:text-green-400",
  private: "bg-red-100 text-red-800 dark:bg-red-900/30 dark:text-red-400",
  restricted:
    "bg-amber-100 text-amber-800 dark:bg-amber-900/30 dark:text-amber-400",
};

type Props = {
  documents: DocumentDTO[] | undefined;
  isLoading: boolean;
  error: Error | null;
};

export function DocumentsTable({ documents, isLoading }: Props) {
  const [currentPage, setCurrentPage] = useState(1);
  const itemsPerPage = 4;
  const totalPages = Math.ceil(10 / itemsPerPage);
  const startIdx = (currentPage - 1) * itemsPerPage;
  const paginatedDocs = documents?.slice(startIdx, startIdx + itemsPerPage);
  const { id } = useAuthStore((state) => state.user) || {};

  const formatFileSize = (bytes: number): string => {
    if (bytes === 0) return "0 B";

    const units = ["B", "KB", "MB", "GB", "TB"];
    const i = Math.floor(Math.log(bytes) / Math.log(1024));

    return `${(bytes / Math.pow(1024, i)).toFixed(2)} ${units[i]}`;
  };

  const formatDateOnly = (isoString: string): string => {
    return new Date(isoString).toISOString().split("T")[0];
  };

  const formatName = (userId: string) => {
    if (id === userId) {
      return "You";
    }
    return getUserNameFromUserId(userId);
  };

  if (isLoading) {
    return (
      <div className="width-full flex justify-center items-center">
        <LoadingSpinner size="lg" />
      </div>
    );
  }
  return (
    <div className="space-y-4">
      <div className="border border-border rounded-lg overflow-hidden">
        <table className="w-full">
          <thead className="bg-muted border-b border-border">
            <tr>
              <th className="px-6 py-3 text-left text-sm font-semibold text-foreground">
                Title
              </th>
              <th className="px-6 py-3 text-left text-sm font-semibold text-foreground hidden md:table-cell">
                Owner
              </th>
              <th className="px-6 py-3 text-left text-sm font-semibold text-foreground hidden lg:table-cell">
                Created
              </th>
              <th className="px-6 py-3 text-left text-sm font-semibold text-foreground">
                Access
              </th>
              <th className="px-6 py-3 text-left text-sm font-semibold text-foreground hidden sm:table-cell">
                Size
              </th>
              <th className="px-6 py-3 text-left text-sm font-semibold text-foreground hidden md:table-cell">
                Tags
              </th>
              <th className="px-6 py-3 text-right text-sm font-semibold text-foreground">
                Actions
              </th>
            </tr>
          </thead>

          {paginatedDocs?.length || 0 > 0 ? (
            <tbody className="divide-y divide-border">
              {paginatedDocs?.map((doc) => (
                <tr
                  key={doc.id}
                  className="hover:bg-muted/50 transition-colors"
                >
                  <td className="px-6 py-4 text-sm font-medium text-foreground">
                    {doc.title}
                  </td>
                  <td className="px-6 py-4 text-sm text-muted-foreground hidden md:table-cell">
                    {formatName(doc.ownerId)}
                  </td>
                  <td className="px-6 py-4 text-sm text-muted-foreground hidden lg:table-cell">
                    {formatDateOnly(doc.createdAt)}
                  </td>
                  <td className="px-6 py-4">
                    <Badge
                      className={`capitalize ${
                        accessTypeColors[doc.documentAccessType.toLowerCase()]
                      }`}
                    >
                      {doc.documentAccessType}
                    </Badge>
                  </td>
                  <td className="px-6 py-4 text-sm text-muted-foreground hidden sm:table-cell">
                    {formatFileSize(doc.fileSizeBytes)}
                  </td>
                  <td className="px-6 py-4 hidden md:table-cell">
                    <div className="flex flex-wrap gap-1">
                      {doc.tags.map((tag) => (
                        <Badge
                          key={tag}
                          variant="secondary"
                          className="text-xs"
                        >
                          #{tag}
                        </Badge>
                      ))}
                    </div>
                  </td>
                  <td className="px-6 py-4 text-right">
                    <ActionMenu documentId={doc.id} fileName={doc.fileName} />
                  </td>
                </tr>
              ))}
            </tbody>
          ) : null}
        </table>
        {documents?.length === 0 ? (
          <div className="w-full flex justify-center p-4">
            <span className="text-2xl font-bold">No documents were found</span>
          </div>
        ) : null}
      </div>

      <div className="flex items-center justify-between text-sm text-muted-foreground">
        <span>
          Page {currentPage} of {totalPages}
        </span>
        <div className="flex gap-2">
          <button
            onClick={() => setCurrentPage((p) => Math.max(1, p - 1))}
            disabled={currentPage === 1}
            className="px-3 py-1 border border-input rounded hover:bg-muted disabled:opacity-50 disabled:cursor-not-allowed"
          >
            Previous
          </button>
          <button
            onClick={() => setCurrentPage((p) => Math.min(totalPages, p + 1))}
            disabled={currentPage === totalPages}
            className="px-3 py-1 border border-input rounded hover:bg-muted disabled:opacity-50 disabled:cursor-not-allowed"
          >
            Next
          </button>
        </div>
      </div>
    </div>
  );
}
