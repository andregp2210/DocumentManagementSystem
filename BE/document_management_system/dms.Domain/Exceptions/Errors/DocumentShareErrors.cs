using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.ValueObjects;

namespace dms.Domain.Exceptions.Errors
{
    public static class DocumentShareErrors
    {
        private const string Prefix = "DocumentShare";

        public static Error DocumentIdRequired() =>
            Error.Create(
                $"{Prefix}_DocumentIdRequired",
                "Document Id is required"
            );

        public static Error UserIdRequired() =>
            Error.Create(
                $"{Prefix}_UserIdRequired",
                "User Id is required"
            );
    }
}
