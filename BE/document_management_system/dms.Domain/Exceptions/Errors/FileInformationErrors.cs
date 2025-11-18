using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.ValueObjects;

namespace dms.Domain.Exceptions.Errors
{
    public static class FileInformationErrors
    {
        private const string Prefix = "FileInformation";

        public static Error FileSizeMustBePositive() =>
            Error.Create(
                $"{Prefix}_FileSizeMustBePositive",
                "File size must be positive"
            );

        public static Error FileSizeExceeded(long maxSizeBytes) =>
            Error.Create(
                $"{Prefix}_FileSizeExceeded",
                $"File size exceeds maximum allowed ({maxSizeBytes / 1_048_576} MB)"
            );

        public static Error UnsupportedExtension(string extension, IEnumerable<string> allowed) =>
            Error.Create(
                $"{Prefix}_UnsupportedExtension",
                $"File type '{extension}' is not supported. Allowed types: {string.Join(", ", allowed)}"
            );

        public static Error UnsupportedContentType(string contentType, IEnumerable<string> allowed) =>
            Error.Create(
                $"{Prefix}_UnsupportedContentType",
                $"Content type '{contentType}' is not supported. Allowed types: {string.Join(", ", allowed)}"
            );
    }
}
