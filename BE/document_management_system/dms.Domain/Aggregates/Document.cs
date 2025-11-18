using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.Commons;
using dms.Contracts.Enums;
using dms.Domain.Exceptions;
using dms.Domain.Exceptions.Errors;
using dms.Domain.ValueObjects;

namespace dms.Domain.Aggregates
{
    public class Document : AuditableEntity
    {
        public string Title { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public string FileName { get; private set; } = string.Empty;
        public FileInformation FileInformation { get; private set; }
        public string ContentType { get; private set; } = string.Empty;
        public DocumentAccessType DocumentAccessType { get; private set; }
        public Guid OwnerId { get; private set; }
        private readonly List<DocumentShare> _shares = new();
        public IReadOnlyCollection<DocumentShare> Shares => _shares.AsReadOnly();
        private readonly List<Tag> _tags = new();
        public IReadOnlyCollection<Tag> Tags => _tags.AsReadOnly();
        public byte[] FileContent { get; private set; } = Array.Empty<byte>();


        private Document() { }

        public Document(
            string title,
            string? description,
            FileInformation fileInformation,
            DocumentAccessType documentAccessType,
            Guid ownerId,
            byte[] fileContent
          )
        {
            ValidateRequiredFields(title, fileInformation, ownerId, fileContent);
            Id = Guid.CreateVersion7();
            Title = title;
            Description = description;
            FileName = fileInformation.FileName;
            FileInformation = fileInformation;
            ContentType = fileInformation.ContentType;
            DocumentAccessType = documentAccessType;
            OwnerId = ownerId;
            FileContent = fileContent;
        }

        private void ValidateRequiredFields(string title, FileInformation fileInformation, Guid ownerId, byte[] fileContent)
        {
            ValidateMetaData(title);
            if (fileContent == null || fileContent.Length == 0)
                throw new DomainException(DocumentErrors.FileContentRequired());
            if (fileInformation is null)
                throw new DomainException(DocumentErrors.FileSizeRequired());
            if (ownerId == Guid.Empty)
                throw new DomainException(DocumentErrors.OwnerIdRequired());
        }
        private void ValidateMetaData(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException(DocumentErrors.TitleRequired());
        }
        public void ShareWith(Guid userId, Permission permission)
        {
            if (userId == OwnerId)
                throw new DomainException(DocumentErrors.SharingWithOwnerNotAllowed());
            if (_shares.Any(x => x.SharedWithUserId == userId))
                throw new DomainException(DocumentErrors.AlreadyShared(userId));

            var documentShare = new DocumentShare(Id, userId, permission);
            _shares.Add(documentShare);
        }
        public void ChangeSharePermission(Guid userId, Permission permission)
        {
            var sharedDocument = _shares.FirstOrDefault(share => share.SharedWithUserId == userId);
            if (sharedDocument is null)
                throw new DomainException(DocumentErrors.NotSharedWithUser(userId));
            sharedDocument.ChangePermission(permission);
        }
        public void RevokeAccess(Guid userId)
        {
            var sharedDocument = _shares.FirstOrDefault(share => share.SharedWithUserId == userId);
            if (sharedDocument is null)
                throw new DomainException(DocumentErrors.NotSharedWithUser(userId));
            _shares.Remove(sharedDocument);
        }
        public void UpdateDocumentAccessType(DocumentAccessType documentAccessType)
        {
            if (DocumentAccessType == documentAccessType)
                return;
            DocumentAccessType = documentAccessType;
        }
        public void AddTags(IEnumerable<Tag> tags)
        {
            foreach (var tag in tags)
            {
                if (!_tags.Any(x => x.Value == tag.Value))
                {
                    _tags.Add(tag);
                }
            }
        }
        public void RemoveTag(Guid tagId)
        {
            var tag = _tags.FirstOrDefault(tag => tag.Id == tagId);
            if (tag is null)
                throw new DomainException(DocumentErrors.TagNotFound());
            _tags.Remove(tag);
        }
        public void UpdateMetadata(string title, string? description)
        {
            ValidateMetaData(title);
            Title = title;
            Description = description;
        }

        public void UpdateFile(FileInformation fileInformation, byte[] fileContent)
        {
            if (fileContent == null || fileContent.Length == 0)
                throw new DomainException(DocumentErrors.FileContentRequired());

            FileInformation = fileInformation;
            FileName = fileInformation.FileName;
            ContentType = fileInformation.ContentType;
            FileContent = fileContent;
        }
    }
}
