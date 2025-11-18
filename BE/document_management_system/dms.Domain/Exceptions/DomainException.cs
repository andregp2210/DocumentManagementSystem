using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.ValueObjects;

namespace dms.Domain.Exceptions
{
    public class DomainException : Exception
    {
        public Error Error { get; }
        public DomainException(Error error) : base(error.Message)
        {
            Error = error;
        }

        public string ErrorCode => Error.Code;
    }
}
