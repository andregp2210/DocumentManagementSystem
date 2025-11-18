using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dms.Domain.Commons
{
    public class AuditableEntity : Entity
    {
        public Guid CreatedBy { get;  set; }
        public DateTime CreatedAt { get;  set; }
        public Guid? UpdatedBy { get;  set; }
        public DateTime? UpdatedAt { get;  set; }

    }
}
