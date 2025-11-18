import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from "@/modules/core/components/ui/dropdown-menu";
import { useDeleteDocumentAction } from "@/modules/documents/hooks/useDeleteDocumentAction";
import { useDownloadDocumentAction } from "@/modules/documents/hooks/useDownloadDocumentAction";
import { useGetDocumentAction } from "@/modules/documents/hooks/useGetDocumentAction";
import { useDocumentStore } from "@/modules/documents/states/documentStore";
import { useUIStore } from "@/modules/documents/states/uiStore";

type Props = { documentId: string; fileName: string };

export const ActionMenu = ({ documentId, fileName }: Props) => {
  const { handleDelete, isDeleting } = useDeleteDocumentAction();
  const { handleDownload, isDownloading } = useDownloadDocumentAction();
  const { handleGetInfo, isLoading } = useGetDocumentAction();
  const { setShowSharesModal } = useUIStore();
  const { setSelectedDocumentId } = useDocumentStore();

  return (
    <DropdownMenu>
      <DropdownMenuTrigger asChild>
        <button className="p-1 hover:bg-muted rounded-md transition-colors">
          {/* More vertical icon */}
          <svg className="w-4 h-4" fill="currentColor" viewBox="0 0 24 24">
            <circle cx="12" cy="5" r="2" />
            <circle cx="12" cy="12" r="2" />
            <circle cx="12" cy="19" r="2" />
          </svg>
        </button>
      </DropdownMenuTrigger>
      <DropdownMenuContent align="end">
        <DropdownMenuItem
          disabled={isLoading}
          onClick={() => handleGetInfo(documentId)}
        >
          <svg
            className="w-4 h-4 mr-2"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth={2}
              d="M15 12a3 3 0 11-6 0 3 3 0 016 0z"
            />
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth={2}
              d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z"
            />
          </svg>
          <span>View</span>
        </DropdownMenuItem>
        <DropdownMenuItem
          disabled={isDownloading}
          onClick={() => handleDownload(documentId, fileName)}
        >
          <svg
            className="w-4 h-4 mr-2"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth={2}
              d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"
            />
          </svg>
          <span>Download</span>
        </DropdownMenuItem>
        <DropdownMenuItem
          onClick={() => {
            setSelectedDocumentId(documentId);
            setShowSharesModal(true);
          }}
        >
          <svg
            className="w-4 h-4 mr-2"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth={2}
              d="M8.684 13.342C9.577 14.591 10 16.114 10 17.5c0 5.523-4.477 10-10 10S-10 22.477-10 17s4.477-10 10-10c1.5 0 2.926.418 4.15 1.146M16 12a4 4 0 11-8 0 4 4 0 018 0zm6 0a2 2 0 11-4 0 2 2 0 014 0z"
            />
          </svg>
          <span>Share</span>
        </DropdownMenuItem>
        <DropdownMenuItem
          disabled={isDeleting}
          onClick={() => handleDelete(documentId, fileName)}
          className="text-destructive"
        >
          <svg
            className="w-4 h-4 mr-2"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth={2}
              d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"
            />
          </svg>
          <span>Delete</span>
        </DropdownMenuItem>
      </DropdownMenuContent>
    </DropdownMenu>
  );
};
