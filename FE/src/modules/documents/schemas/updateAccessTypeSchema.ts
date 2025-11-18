import { z } from "zod";
import { documentAccessType } from "../types/document.types";

const documentAccessTypeSchema = z
  .enum(documentAccessType)
  .refine((val) => val, { message: "Permission must be Read or Write" });

export const updateAccessTypeSchema = z.object({
  documentAccessType: documentAccessTypeSchema,
});

export type UpdateAccessTypeFormData = z.infer<typeof updateAccessTypeSchema>;
