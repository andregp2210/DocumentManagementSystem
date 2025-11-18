import { useEffect } from "react";
import { usePublicDocuments } from "../../hooks";
import { useUIStore } from "../../states/uiStore";
import { DocumentsTable } from "../DocumentsTable";

export const PublicDocumentsTab = () => {
  const { data, isLoading, error } = usePublicDocuments();
  const setDocumentCounts = useUIStore((state) => state.setDocumentCounts);

  useEffect(() => {
    if (isLoading) return;
    setDocumentCounts({ publicDocuments: data?.length || 0 });
  }, [data, isLoading]);
  return (
    <DocumentsTable documents={data} isLoading={isLoading} error={error} />
  );
};
