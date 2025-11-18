import { z } from "zod";
import { documentAccessType, permissions } from "../types/document.types";

const MAX_FILE_SIZE = 10 * 1024 * 1024; // 10MB
const ACCEPTED_FILE_TYPES = [
  "application/pdf",
  "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
  "text/plain",
];

const ACCEPTED_EXTENSIONS = [".pdf", ".docx", ".txt"];

const permissionSchema = z
  .enum(permissions)
  .refine((val) => val, { message: "Permission must be Read or Write" });

const documentAccessTypeSchema = z
  .enum(documentAccessType)
  .refine((val) => val, { message: "Permission must be Read or Write" });

// Schema for each share item
export const shareWithItemSchema = z.object({
  userId: z.string("Invalid user ID"),
  permission: permissionSchema,
});

// Schema for updating document
export const updateDocumentSchema = z.object({
  title: z
    .string()
    .min(1, "Title is required")
    .max(70, "Title cannot exceed 70 characters")
    .trim(),

  description: z
    .string()
    .max(500, "Description cannot exceed 500 characters")
    .trim()
    .optional()
    .or(z.literal("")),

  tags: z
    .array(
      z
        .string()
        .min(1, "Tag cannot be empty")
        .max(15, "Tag cannot exceed 15 characters")
        .regex(
          /^[a-zA-Z0-9_]+$/,
          "Tags can only contain letters, numbers, and underscores"
        )
        .transform((val) => val.toLowerCase().trim())
    )
    .max(10, "Cannot add more than 10 tags"),

  documentAccessType: documentAccessTypeSchema,
  file: z
    .instanceof(File)
    .refine((file) => file.size > 0, {
      message: "File cannot be empty",
    })
    .refine((file) => file.size <= MAX_FILE_SIZE, {
      message: "File size must be less than 10MB",
    })
    .refine(
      (file) => {
        const extension = file.name
          .toLowerCase()
          .substring(file.name.lastIndexOf("."));
        return ACCEPTED_EXTENSIONS.includes(extension);
      },
      {
        message: "Only PDF, DOCX, and TXT files are allowed",
      }
    )
    .refine((file) => ACCEPTED_FILE_TYPES.includes(file.type), {
      message: "Invalid file type detected",
    })
    .optional(), // File is optional on update
});

export type UpdateDocumentFormData = z.infer<typeof updateDocumentSchema>;
