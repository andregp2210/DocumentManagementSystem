using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.ValueObjects;

namespace dms.Domain.Exceptions.Errors
{
    public static class TagErrors
    {
        private const string Prefix = "Tag";
        public static Error Empty() =>
       Error.Create(
           $"{Prefix}_Empty",
           "Tag can not be empty"
       );

        public static Error LimitExceeded(int maxLength) =>
            Error.Create(
                $"{Prefix}_LimitExceeded",
                $"Tag can not exceed {maxLength} characters"
            );

        public static Error InvalidFormat() =>
            Error.Create(
                $"{Prefix}_InvalidFormat",
                "Tag can only contain letters, numbers, and underscores"
            );

        public static Error Blacklisted(string value) =>
            Error.Create(
                $"{Prefix}_Blacklisted",
                $"Tag '{value}' contains prohibited content"
            );
    }
}
