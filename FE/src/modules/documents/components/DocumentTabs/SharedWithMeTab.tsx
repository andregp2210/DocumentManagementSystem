import { useEffect } from "react";
import { useSharedWithMe } from "../../hooks";
import { useUIStore } from "../../states/uiStore";
import { DocumentsTable } from "../DocumentsTable";

export const SharedWithMeTab = () => {
  const { data, isLoading, error } = useSharedWithMe();
  const setDocumentCounts = useUIStore((state) => state.setDocumentCounts);

  useEffect(() => {
    if (isLoading) return;
    setDocumentCounts({ sharedWithMe: data?.length || 0 });
  }, [data, isLoading]);
  return (
    <DocumentsTable documents={data} isLoading={isLoading} error={error} />
  );
};
