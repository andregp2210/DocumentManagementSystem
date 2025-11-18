using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.Contracts.Persistence;
using dms.Application.Contracts.Repositories;
using dms.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace dms.Persistence.Repositories
{
    public class TagRepository : EFRepository<Tag>, ITagRepository
    {
        public TagRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Tag> FindOrCreateAsync(Tag tag, CancellationToken cancellationToken = default)
        {
            var existingTag = await _dbSet
                .FirstOrDefaultAsync(_tag => _tag.Value == tag.Value, cancellationToken);
            if (existingTag is not null)
                return existingTag;

            await CreateAsync(tag, cancellationToken);
            return tag;
        }

        public Task<IEnumerable<Tag>> GetByDocumentIdAsync(Guid documentId, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
