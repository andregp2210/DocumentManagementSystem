// useUpdateDocumentForm.ts
import { useEffect } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useDocumentStore } from "../states/documentStore";
import {
  updateDocumentSchema,
  type UpdateDocumentFormData,
} from "../schemas/updateDocumentSchema";

export function useUpdateDocumentForm() {
  const { document } = useDocumentStore();

  const form = useForm<UpdateDocumentFormData>({
    resolver: zodResolver(updateDocumentSchema),
    defaultValues: {
      title: "",
      description: "",
      tags: [],
      documentAccessType: "Private",
      file: undefined,
    },
  });

  useEffect(() => {
    if (!document) return;

    form.reset({
      title: document.title,
      description: document.description ?? "",
      tags: document.tags ?? [],
      documentAccessType: document.documentAccessType,
      file: undefined,
    });
  }, [document]);

  return {
    ...form,
    watched: {
      title: form.watch("title") || "",
      description: form.watch("description") || "",
      documentAccessType: form.watch("documentAccessType"),
      tags: form.watch("tags"),
      file: form.watch("file"),
    },
  };
}
