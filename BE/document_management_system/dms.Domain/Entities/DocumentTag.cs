using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.Commons;

namespace dms.Domain.Entities
{
    public class DocumentTag : AuditableEntity
    {
        public Guid DocumentId { get; private set; }
        public Guid TagId { get; private set; }

        private DocumentTag() { }

        public DocumentTag(Guid documentId, Guid tagId)
        {
            DocumentId = documentId;
            TagId = tagId;
        }
    }
}
