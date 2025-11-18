import { z } from "zod";
import { permissions } from "../types/document.types";

const permissionSchema = z
  .enum(permissions)
  .refine((val) => val, { message: "Permission must be Read or Write" });

export const shareWithItemSchema = z.object({
  userId: z.string("Invalid user ID"),
  permission: permissionSchema,
});

export const shareDocumentSchema = z.object({
  sharesWith: z
    .array(shareWithItemSchema)
    .max(50, "Cannot share with more than 50 users"),
});

export type ShareDocumentFormData = z.infer<typeof shareDocumentSchema>;
