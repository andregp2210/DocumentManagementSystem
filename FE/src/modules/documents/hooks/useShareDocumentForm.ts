import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useDocumentStore } from "../states/documentStore";
import { useEffect } from "react";
import {
  shareDocumentSchema,
  type ShareDocumentFormData,
} from "../schemas/shareDocumentSchema";

export function useShareDocumentForm() {
  const { document = null } = useDocumentStore();

  const form = useForm<ShareDocumentFormData>({
    resolver: zodResolver(shareDocumentSchema),
    defaultValues: {
      sharesWith: [],
    },
  });

  useEffect(() => {
    form.reset({
      sharesWith: document?.shares ?? [],
    });
  }, [document]);

  return {
    ...form,
    watched: {
      sharesWith: form.watch("sharesWith"),
    },
  };
}
