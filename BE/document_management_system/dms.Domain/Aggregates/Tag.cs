using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.Commons;
using dms.Domain.Exceptions;
using dms.Domain.Exceptions.Errors;

namespace dms.Domain.Aggregates
{
    public class Tag : AuditableEntity
    {
        public string Value { get; set; }
        private static readonly HashSet<string> _blacklistedWords = new(
        StringComparer.OrdinalIgnoreCase)
    {
        "stupid", "fuck", "shit",
    };
        private const int MaxLength = 15;

        private Tag() { }

        public Tag(string value)
        {
            Validate(value);
            Id = Guid.CreateVersion7();
            Value = Normalize(value);
        }

        private void Validate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException(TagErrors.Empty());
            var normalized = Normalize(value);
            if (normalized.Length > MaxLength)
                throw new DomainException(TagErrors.LimitExceeded(MaxLength));
            if (!IsValidFormat(normalized))
                throw new DomainException(TagErrors.InvalidFormat());
            if (_blacklistedWords.Contains(normalized))
                throw new DomainException(TagErrors.Blacklisted(normalized));
        }

        private string Normalize(string value)
        {
            return value.Trim().ToLowerInvariant().TrimStart('#');
        }

        private bool IsValidFormat(string value)
        {
            return value.All(c => char.IsLetterOrDigit(c) || c == '_');
        }
    }
}
