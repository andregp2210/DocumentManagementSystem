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

import { useUIStore } from "../../states/uiStore";
import { useDocumentStore } from "../../states/documentStore";

import { useState } from "react";
import { useUpdateDocumentForm } from "../../hooks/useUpdateDocumentForm";
import { useUpdateDocumentLogic } from "../../hooks/useUpdateDocumentLogic";

export function UpdateDocumentModal() {
  const { showUpdateModal: open } = useUIStore();
  const { document } = useDocumentStore() || {};

  const [updateFile, setUpdateFile] = useState(false);

  const {
    register,
    control,
    handleSubmit,
    formState: { errors },
    watched,
    setValue,
    reset,
  } = useUpdateDocumentForm();

  const { updateMutation, handleClose, submit } = useUpdateDocumentLogic(reset);

  const closeModal = () => {
    reset();
    setUpdateFile(false);
    handleClose();
  };

  const handleCloseModal = (value: boolean) => {
    if (!value) closeModal();
  };

  const currentFileName = document?.fileName || "";

  return (
    <Dialog open={open} onOpenChange={handleCloseModal}>
      <DialogContent className="max-w-2xl max-h-[90vh] overflow-y-auto">
        <DialogHeader>
          <DialogTitle>Update Document</DialogTitle>
        </DialogHeader>

        <form
          onSubmit={handleSubmit((data) =>
            submit({
              ...data,
              id: document?.id || "",
            })
          )}
          className="space-y-6"
        >
          {/* Title */}
          <Field data-invalid={!!errors.title}>
            <FieldLabel>
              Title <span className="text-destructive">*</span>
            </FieldLabel>
            <Input {...register("title")} maxLength={70} />
            {errors.title && <FieldError>{errors.title.message}</FieldError>}
          </Field>

          {/* Description */}
          <Field data-invalid={!!errors.description}>
            <FieldLabel>Description</FieldLabel>
            <Textarea rows={3} maxLength={500} {...register("description")} />
            {errors.description && (
              <FieldError>{errors.description.message}</FieldError>
            )}
          </Field>

          {/* Update File Checkbox */}
          <div className="flex items-center gap-2">
            <input
              type="checkbox"
              id="updateFile"
              checked={updateFile}
              onChange={(e) => {
                setUpdateFile(e.target.checked);
                if (!e.target.checked) {
                  setValue("file", undefined as any);
                }
              }}
            />
            <label htmlFor="updateFile" className="text-sm">
              Actualizar archivo
            </label>
          </div>

          {/* File Section */}
          {updateFile ? (
            <Field data-invalid={!!errors.file}>
              <FieldLabel>
                New File <span className="text-destructive">*</span>
              </FieldLabel>
              <FileDropzone
                selectedFile={watched.file || null}
                onFileSelect={(file) => setValue("file", file)}
                onFileRemove={() => setValue("file", undefined as any)}
                disabled={false}
              />
              {errors.file && <FieldError>{errors.file.message}</FieldError>}
            </Field>
          ) : (
            <Field>
              <FieldLabel>Current File</FieldLabel>
              <p className="text-sm bg-muted p-3 rounded border">
                {currentFileName}
              </p>
            </Field>
          )}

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
                  disabled={false}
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
                  disabled={false}
                />
              )}
            />
          </Field>

          {updateMutation.isPending && (
            <div className="space-y-2">
              <div className="w-full h-2 bg-muted rounded-full overflow-hidden">
                <div className="h-full bg-primary w-full animate-pulse" />
              </div>
            </div>
          )}

          <DialogFooter>
            <Button type="button" variant="outline" onClick={closeModal}>
              Cancel
            </Button>

            <Button type="submit" disabled={updateMutation.isPending}>
              {updateMutation.isPending ? "Updating..." : "Update Document"}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
