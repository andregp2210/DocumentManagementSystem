using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.ValueObjects;

namespace dms.Domain.Exceptions.Errors
{
    public static class DocumentErrors
    {
        private const string Prefix = "Document";

        public static Error NotFound(Guid documentId) =>
        Error.Create(
            $"{Prefix}_NotFound",
            $"Document with ID '{documentId}' was not found"
        );

        public static Error SizeExceeded(long actualSize, long maxSize) =>
            Error.Create(
                $"{Prefix}_SizeExceeded",
                $"Document size {actualSize} bytes exceeds maximum allowed size of {maxSize} bytes"
            );
        public static Error FileContentRequired() =>
            Error.Create("Document.FileContentRequired", "File content cannot be empty");

        public static Error ContentTypeRequired() =>
            Error.Create(
                $"{Prefix}_ContentTypeRequired",
                "Content type is required"
            );

        public static Error FileNameRequired() =>
            Error.Create(
                $"{Prefix}_FileNameRequired",
                "File name is required"
            );

        public static Error FileSizeRequired() =>
            Error.Create(
                $"{Prefix}_FileSizeRequired",
                "File size is required"
            );

        public static Error OwnerIdRequired() =>
            Error.Create(
                $"{Prefix}_OwnerIdRequired",
                "Owner Id is required"
            );

        public static Error TitleRequired() =>
            Error.Create(
                $"{Prefix}_TitleRequired",
                "Title is required"
            );

        public static Error SharingWithOwnerNotAllowed() =>
            Error.Create(
                $"{Prefix}_SharingWithOwnerNotAllowed",
                "Document can not be shared with the owner"
            );

        public static Error AlreadyShared(Guid userId) =>
            Error.Create(
                $"{Prefix}_AlreadyShared",
                $"This document was already shared with user: {userId}"
            );

        public static Error NotSharedWithUser(Guid userId) =>
            Error.Create(
                $"{Prefix}_NotSharedWithUser",
                $"Document is not shared with user: {userId}"
            );

        public static Error TagNotFound() =>
            Error.Create(
                $"{Prefix}_TagNotFound",
                "Tag not found"
            );
    }
}
