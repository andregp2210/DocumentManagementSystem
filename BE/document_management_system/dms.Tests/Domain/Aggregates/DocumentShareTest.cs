using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.Aggregates;
using dms.Contracts.Enums;
using dms.Domain.Exceptions;
using dms.Domain.Exceptions.Errors;

namespace dms.Tests.Domain.Aggregates
{
    [TestClass]
    public class DocumentShareTest
    {
        [TestMethod]
        public void DocumentShare_ShouldBe_Created()
        {
            var documentId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var permission = Permission.Read;

            var share = new DocumentShare(documentId, userId, permission);

            Assert.AreNotEqual(Guid.Empty, share.Id);
            Assert.AreEqual(documentId, share.DocumentId);
            Assert.AreEqual(userId, share.SharedWithUserId);
            Assert.AreEqual(permission, share.Permission);
        }

        [TestMethod]
        public void Validate_Should_ReturnError_When_DocumentId_IsEmpty()
        {
            var userId = Guid.NewGuid();

            var ex = Assert.ThrowsException<DomainException>(
                () => new DocumentShare(Guid.Empty, userId, Permission.Read));

            var error = DocumentShareErrors.DocumentIdRequired();

            Assert.AreEqual(error.Code, ex.ErrorCode);
        }
        [TestMethod]
        public void Validate_Should_ReturnError_When_SharedWithUserId_IsEmpty()
        {
            var documentId = Guid.NewGuid();

            var ex = Assert.ThrowsException<DomainException>(
                () => new DocumentShare(documentId, Guid.Empty, Permission.Read));

            var error = DocumentShareErrors.UserIdRequired();

            Assert.AreEqual(error.Code, ex.ErrorCode);
        }

        [TestMethod]
        public void ChangePermission_Should_Update_Permission()
        {
            var share = new DocumentShare(Guid.NewGuid(), Guid.NewGuid(), Permission.Read);

            share.ChangePermission(Permission.Write);

            Assert.AreEqual(Permission.Write, share.Permission);
        }

        [TestMethod]
        public void ChangePermission_Should_DoNothing_When_Permission_IsSame()
        {
            var share = new DocumentShare(Guid.NewGuid(), Guid.NewGuid(), Permission.Read);

            share.ChangePermission(Permission.Read);

            Assert.AreEqual(Permission.Read, share.Permission);
        }
    }
}
