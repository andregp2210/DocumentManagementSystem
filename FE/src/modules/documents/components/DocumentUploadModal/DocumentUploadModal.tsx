import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogFooter,
} from "@/modules/core/components/ui/dialog";
import { Button } from "@/modules/core/components/ui/button";
import { Input } from "@/modules/core/components/ui/input";
import { Textarea } from "@/modules/core/components/ui/textarea";
import {
  Field,
  FieldLabel,
  FieldError,
} from "@/modules/core/components/ui/field";

import { Controller } from "react-hook-form";
import { FileDropzone } from "./FileDropzone";
import { TagsInput } from "./TagsInput";
import { AccessTypeSelector } from "./AccessTypeSelector";

import { useDocumentUploadForm } from "../../hooks/useDocumentUploadForm";
import { useDocumentUploadLogic } from "../../hooks/useDocumentUploadLogic";
import { useUIStore } from "../../states/uiStore";
import { useDocumentStore } from "../../states/documentStore";
import { permissions } from "../../types/document.types";

export function DocumentUploadModal() {
  const { showCreateModal: open } = useUIStore();
  const { selectedDocumentPermission } = useDocumentStore();

  const isReadOnly = selectedDocumentPermission === permissions[0];

  const {
    register,
    control,
    handleSubmit,
    formState: { errors },
    setValue,
    reset,
    watched,
  } = useDocumentUploadForm();

  const { uploadMutation, handleClose, submit } = useDocumentUploadLogic(reset);

  const closeModal = () => {
    reset();
    handleClose();
  };

  const handleCloseModal = (value: boolean) => {
    if (!value) {
      handleClose();
    }
  };

  return (
    <Dialog open={open} onOpenChange={handleCloseModal}>
      <DialogContent className="max-w-2xl max-h-[90vh] overflow-y-auto">
        <DialogHeader>
          <DialogTitle>Upload Document</DialogTitle>
        </DialogHeader>

        <form
          onSubmit={handleSubmit((data) => submit(data, watched.file))}
          className="space-y-6"
        >
          {/* Title */}
          <Field data-invalid={!!errors.title}>
            <FieldLabel htmlFor="title">
              Title <span className="text-destructive">*</span>
            </FieldLabel>
            <Input
              id="title"
              {...register("title")}
              maxLength={70}
              disabled={isReadOnly}
            />
            <div className="flex justify-between text-xs text-muted-foreground">
              {errors.title && <FieldError>{errors.title.message}</FieldError>}
              <span>{watched.title.length}/70</span>
            </div>
          </Field>

          {/* Description */}
          <Field data-invalid={!!errors.description}>
            <FieldLabel>Description (optional)</FieldLabel>
            <Textarea
              {...register("description")}
              maxLength={500}
              rows={3}
              disabled={isReadOnly}
            />
            <div className="flex justify-between text-xs text-muted-foreground">
              {errors.description && (
                <FieldError>{errors.description.message}</FieldError>
              )}
              <span>{watched.description.length}/500</span>
            </div>
          </Field>

          {/* File */}
          <Field data-invalid={!!errors.file}>
            <FieldLabel>
              File Upload <span className="text-destructive">*</span>
            </FieldLabel>
            <FileDropzone
              selectedFile={watched.file || null}
              onFileSelect={(file) => setValue("file", file)}
              onFileRemove={() => setValue("file", undefined as any)}
              disabled={isReadOnly}
            />
            {errors.file && <FieldError>{errors.file.message}</FieldError>}
          </Field>

          {/* Tags */}
          <Field>
            <FieldLabel>Tags</FieldLabel>
            <Controller
              name="tags"
              control={control}
              render={({ field }) => (
                <TagsInput
                  tags={field.value}
                  onTagsChange={field.onChange}
                  disabled={isReadOnly}
                />
              )}
            />
          </Field>

          {/* Access Type */}
          <Field>
            <FieldLabel>Access Type</FieldLabel>
            <Controller
              name="documentAccessType"
              control={control}
              render={({ field }) => (
                <AccessTypeSelector
                  value={field.value}
                  onChange={field.onChange}
                  disabled={isReadOnly}
                />
              )}
            />
          </Field>

          {uploadMutation.isPending && (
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
              disabled={uploadMutation.isPending}
            >
              Cancel
            </Button>

            <Button
              type="submit"
              disabled={!watched.file || uploadMutation.isPending || isReadOnly}
            >
              {uploadMutation.isPending ? "Uploading..." : "Upload Document"}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
