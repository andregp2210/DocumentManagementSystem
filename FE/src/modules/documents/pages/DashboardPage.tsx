import { DocumentUploadModal } from "../components/DocumentUploadModal/DocumentUploadModal";
import {
  Tabs,
  TabsContent,
  TabsList,
  TabsTrigger,
} from "@/modules/core/components/ui/tabs";
import { Badge } from "@/modules/core/components/ui/badge";
import { MyDocumentsTab } from "../components/DocumentTabs/MyDocumentsTab";
import { PublicDocumentsTab } from "../components/DocumentTabs/PublicDocumentsTab";
import { SharedWithMeTab } from "../components/DocumentTabs/SharedWithMeTab";
import { useUIStore } from "../states/uiStore";
import { ShareDocumentModal } from "../components/ShareDocumentModal/ShareDocumentModal";
import { UpdateDocumentModal } from "../components/DocumentUploadModal/UpdateDocumentModal";
import { MainLoader } from "@/modules/core/components/common/MainLoader";

export const DashboardPage = () => {
  const { documentCounts, setShowCreateModal, showLoader } = useUIStore();
  const { myDocuments, sharedWithMe, publicDocuments } = documentCounts;

  return (
    <div className="min-h-screen bg-background">
      <main className="container mx-auto p-4 md:p-8 max-w-7xl">
        <div className="space-y-4">
          <div className="w-full flex justify-end">
            <button
              onClick={() => setShowCreateModal(true)}
              className="px-4 py-2 bg-primary text-primary-foreground rounded-lg text-sm font-medium hover:bg-primary/90 transition-colors w-full md:w-auto"
            >
              Upload Document
            </button>
          </div>

          <Tabs defaultValue="my-documents">
            <TabsList>
              <TabsTrigger value="my-documents">
                My Documents
                <Badge variant="secondary" className="ml-2">
                  {myDocuments}
                </Badge>
              </TabsTrigger>
              <TabsTrigger value="shared">
                Shared With Me
                {sharedWithMe ? (
                  <Badge variant="secondary" className="ml-2">
                    {sharedWithMe}
                  </Badge>
                ) : null}
              </TabsTrigger>
              <TabsTrigger value="public">
                Public
                {publicDocuments ? (
                  <Badge variant="secondary" className="ml-2">
                    {publicDocuments}
                  </Badge>
                ) : null}
              </TabsTrigger>
            </TabsList>

            <TabsContent value="my-documents">
              <MyDocumentsTab />
            </TabsContent>

            <TabsContent value="shared">
              <SharedWithMeTab />
            </TabsContent>

            <TabsContent value="public">
              <PublicDocumentsTab />
            </TabsContent>
          </Tabs>
        </div>
      </main>

      <DocumentUploadModal />
      <UpdateDocumentModal />
      <ShareDocumentModal />
      {showLoader ? (
        <MainLoader fullscreen text="Loading your workspace..." />
      ) : null}
    </div>
  );
};
