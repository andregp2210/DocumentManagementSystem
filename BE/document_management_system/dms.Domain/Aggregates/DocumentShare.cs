using System;
using System.Collections.Generic;
using System.Text;
using dms.Domain.Commons;
using dms.Contracts.Enums;
using dms.Domain.Exceptions;
using dms.Domain.Exceptions.Errors;

namespace dms.Domain.Aggregates
{
    public class DocumentShare : AuditableEntity
    {
        public Guid DocumentId { get; private set; }
        public Guid SharedWithUserId { get; private set; }
        public Permission Permission { get; private set; }

        public DocumentShare(Guid documentId, Guid sharedWithUserId, Permission permission)
        {
            ValidateRequiredFields(documentId, sharedWithUserId);
            Id = Guid.CreateVersion7();
            DocumentId = documentId;
            SharedWithUserId = sharedWithUserId;
            Permission = permission;
        }

        private void ValidateRequiredFields(Guid documentId, Guid sharedWithUserId)
        {
            if (documentId == Guid.Empty)
                throw new DomainException(DocumentShareErrors.DocumentIdRequired());
            if (sharedWithUserId == Guid.Empty)
                throw new DomainException(DocumentShareErrors.UserIdRequired());
        }

        public void ChangePermission(Permission newPermission)
        {
            if (newPermission == Permission)
                return;
            Permission = newPermission;
        }

    }
}
