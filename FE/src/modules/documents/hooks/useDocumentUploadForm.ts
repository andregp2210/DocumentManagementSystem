// useDocumentUploadForm.ts
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import {
  createDocumentSchema,
  type CreateDocumentFormData,
} from "../schemas/createDocumentSchema";
import { useDocumentStore } from "../states/documentStore";
import { useEffect } from "react";

export function useDocumentUploadForm() {
  const { document = null } = useDocumentStore();

  const form = useForm<CreateDocumentFormData>({
    resolver: zodResolver(createDocumentSchema),
    defaultValues: {
      title: "",
      description: "",
      documentAccessType: "Private",
      tags: [],
    },
  });

  useEffect(() => {
    form.reset({
      title: document?.title ?? "",
      description: document?.description ?? "",
      tags: document?.tags ?? [],
      file: document
        ? new File([""], document.fileName, { type: document.contentType })
        : undefined,
      documentAccessType: document?.documentAccessType ?? "Private",
    });
  }, [document]);

  return {
    ...form,
    watched: {
      title: form.watch("title") || "",
      description: form.watch("description") || "",
      accessType: form.watch("documentAccessType"),
      tags: form.watch("tags"),
      file: form.watch("file"),
    },
  };
}
