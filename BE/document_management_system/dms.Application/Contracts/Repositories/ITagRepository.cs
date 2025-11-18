using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.Aggregates;

namespace dms.Application.Contracts.Repositories
{
    public interface ITagRepository : IRepository<Tag>
    {
        Task<Tag> FindOrCreateAsync(Tag tag, CancellationToken cancellationToken = default);
        Task<IEnumerable<Tag>> GetByDocumentIdAsync(Guid documentId, CancellationToken cancellationToken = default);
    }
}
