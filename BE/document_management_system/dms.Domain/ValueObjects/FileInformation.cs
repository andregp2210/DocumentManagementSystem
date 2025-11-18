using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.Exceptions;
using dms.Domain.Exceptions.Errors;

namespace dms.Domain.ValueObjects
{
    public class FileInformation
    {
        private const long MaxSizeInBytes = 10_485_760; // 10 MB

        public long FileSizeBytes { get; }
        public string ContentType { get; private set; }
        public string FileName { get; private set; }

        private static readonly HashSet<string> AllowedContentTypes = new(
        StringComparer.OrdinalIgnoreCase)
        {
            "application/pdf",
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            "text/plain",
        };
        private static readonly HashSet<string> AllowedExtensions = new(
        StringComparer.OrdinalIgnoreCase)
        {
            ".pdf", ".docx", ".txt",
        };

        private FileInformation() { }

        public FileInformation(long fileSizeBytes, string contentType, string fileName)
        {
            ValidateRequiredFields(fileSizeBytes, contentType, fileName);
            FileSizeBytes = fileSizeBytes;
            ContentType = contentType;
            FileName = fileName;
        }

        private void ValidateRequiredFields(long fileSizeBytes, string contentType, string fileName)
        {
            if (fileSizeBytes <= 0)
                throw new DomainException(FileInformationErrors.FileSizeMustBePositive());
            if (fileSizeBytes > MaxSizeInBytes)
                throw new DomainException(FileInformationErrors.FileSizeExceeded(MaxSizeInBytes));
            if (string.IsNullOrWhiteSpace(fileName))
                throw new DomainException(DocumentErrors.FileNameRequired());
            if (string.IsNullOrWhiteSpace(contentType))
                throw new DomainException(DocumentErrors.ContentTypeRequired());
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                throw new DomainException(FileInformationErrors.UnsupportedExtension(extension, AllowedExtensions));
            if (!AllowedContentTypes.Contains(contentType.ToLowerInvariant()))
                throw new DomainException(FileInformationErrors.UnsupportedContentType(contentType, AllowedExtensions));
        }

        public double ToMegabytes() => FileSizeBytes / 1_048_576.0;

        public bool IsWithinLimit() => FileSizeBytes <= MaxSizeInBytes;

    }
}
