import { useEffect } from "react";
import { useDocuments } from "../../hooks";
import { useUIStore } from "../../states/uiStore";
import { DocumentsTable } from "../DocumentsTable";

export const MyDocumentsTab = () => {
  const { data, isLoading, error } = useDocuments();
  const setDocumentCounts = useUIStore((state) => state.setDocumentCounts);

  useEffect(() => {
    if (isLoading) return;
    setDocumentCounts({ myDocuments: data?.length || 0 });
  }, [data, isLoading]);
  return (
    <DocumentsTable documents={data} isLoading={isLoading} error={error} />
  );
};
