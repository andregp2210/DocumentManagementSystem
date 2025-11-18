import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogFooter,
} from "@/modules/core/components/ui/dialog";
import { Field, FieldError } from "@/modules/core/components/ui/field";
import { Controller } from "react-hook-form";
import { ShareWithUsers } from "../DocumentUploadModal/ShareWithUsers";
import { Button } from "@/modules/core/components/ui/button";
import { useShareDocumentLogic } from "../../hooks/useShareDocumentLogic";
import { useShareDocumentForm } from "../../hooks/useShareDocumentForm";
import { useUIStore } from "../../states/uiStore";
import { useDocumentStore } from "../../states/documentStore";
import { useSharesDocument } from "../../hooks/useSharesDocument";
import { useEffect } from "react";

export const ShareDocumentModal = () => {
  const { showSharesModal: open } = useUIStore();
  const { selectedDocumentId = "" } = useDocumentStore() || {};
  const documentQuery = useSharesDocument(selectedDocumentId || "");
  const isReadOnly = false;

  const {
    control,
    handleSubmit,
    formState: { errors },
    reset,
  } = useShareDocumentForm();

  const { shareMutation, handleClose, submit } = useShareDocumentLogic(reset);

  const handleCloseModal = (value: boolean) => {
    if (!value) {
      handleClose();
    }
  };

  const closeModal = () => {
    reset();
    handleClose();
  };

  useEffect(() => {
    if (documentQuery.data) {
      reset({
        sharesWith: documentQuery.data,
      });
    }
  }, [documentQuery.data]);

  const getContent = () => (
    <form
      onSubmit={handleSubmit((data) => submit(selectedDocumentId || "", data))}
      className="space-y-6"
    >
      <Field data-invalid={!!errors.sharesWith}>
        <Controller
          name="sharesWith"
          control={control}
          render={({ field }) => (
            <ShareWithUsers
              users={field.value || []}
              onUsersChange={field.onChange}
              disabled={isReadOnly}
            />
          )}
        />
        {errors.sharesWith && (
          <FieldError>{errors.sharesWith.message}</FieldError>
        )}
      </Field>

      {shareMutation.isPending && (
        <div className="space-y-2">
          <div className="w-full h-2 bg-muted rounded-full overflow-hidden">
            <div className="h-full bg-primary w-full animate-pulse" />
          </div>
        </div>
      )}

      <DialogFooter>
        <Button
          type="button"
          variant="outline"
          onClick={closeModal}
          disabled={shareMutation.isPending}
        >
          Cancel
        </Button>

        <Button type="submit" disabled={shareMutation.isPending || isReadOnly}>
          {shareMutation.isPending ? "Sharing..." : "Share Document"}
        </Button>
      </DialogFooter>
    </form>
  );

  return (
    <Dialog open={open} onOpenChange={handleCloseModal}>
      <DialogContent className="max-w-2xl max-h-[90vh] overflow-y-auto">
        <DialogHeader>
          <DialogTitle>Share Document</DialogTitle>
        </DialogHeader>
        {documentQuery.isFetching || documentQuery.isLoading ? (
          <>
            <h1>...Loading</h1>
          </>
        ) : (
          getContent()
        )}
      </DialogContent>
    </Dialog>
  );
};
