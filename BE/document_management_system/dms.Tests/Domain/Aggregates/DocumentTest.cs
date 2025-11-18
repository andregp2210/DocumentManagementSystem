using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.Aggregates;
using dms.Contracts.Enums;
using dms.Domain.Exceptions;
using dms.Domain.Exceptions.Errors;
using dms.Domain.ValueObjects;

namespace dms.Tests.Domain.Aggregates
{
    [TestClass]
    public class DocumentTest
    {
        private Guid _ownerId;
        private FileInformation _fileInfo;
        private const string _title = "Title";
        private const string _description = "Description";
        private const string _fileName = "file.pdf";
        private const string _contentType = "application/pdf";

        private FileInformation CreateDummyFile(
            string? contentType = null,
            string? fileName = null
         )
        {
            return new FileInformation(100, contentType ?? "application/pdf", fileName ?? "file.pdf");
        }

        private FileInformation CreateDummyFileWithNullProps(
            string? contentType = "",
            string? fileName = ""
         )
        {
            return new FileInformation(100, contentType, fileName);
        }

        [TestInitialize]
        public void Setup()
        {
            _ownerId = Guid.NewGuid();
            _fileInfo = new FileInformation(100, "application/pdf", "folder.pdf");
        }

        private Document CreateDocument(
            string? title = _title,
            string? description = _description,
            FileInformation? fileInfo = null,
            DocumentAccessType access = DocumentAccessType.Private,
            Guid? ownerId = null)
        {
            return new Document(
                title!,
                description!,
                fileInfo ?? _fileInfo,
                access,
                ownerId ?? _ownerId,
                Encoding.UTF8.GetBytes("Hello world")
            );
        }

        private Tag CreateTag(string value) => new Tag(value);
        private Guid CreateUserId() => Guid.NewGuid();


        [TestMethod]
        public void Document_ShouldBe_Created()
        {
            var ownerId = Guid.NewGuid();
            var fileInfo = CreateDummyFile();

            var doc = CreateDocument(ownerId: ownerId, title: "Test Document", description: "Description", fileInfo: fileInfo);

            Assert.AreNotEqual(Guid.Empty, doc.Id);
            Assert.AreEqual("Test Document", doc.Title);
            Assert.AreEqual("Description", doc.Description);
            Assert.AreEqual("file.pdf", doc.FileName);
            Assert.AreEqual(fileInfo.FileSizeBytes, doc.FileInformation.FileSizeBytes);
            Assert.AreEqual(fileInfo.ContentType, doc.FileInformation.ContentType);
            Assert.AreEqual("application/pdf", doc.ContentType);
            Assert.AreEqual(DocumentAccessType.Private, doc.DocumentAccessType);
            Assert.AreEqual(ownerId, doc.OwnerId);
        }

        [TestMethod]
        public void Validate_Should_ReturnError_When_Title_IsEmpty()
        {
            var ownerId = Guid.NewGuid();

            var ex = Assert.ThrowsException<DomainException>(() =>
                CreateDocument(title: "")
            );

            var error = DocumentErrors.TitleRequired();
            Assert.AreEqual(error.Code, ex.ErrorCode);
        }

        [TestMethod]
        public void Validate_Should_ReturnError_When_FileName_IsEmpty()
        {
            var ownerId = Guid.NewGuid();
            var ex = Assert.ThrowsException<DomainException>(() =>
            CreateDummyFileWithNullProps(contentType: _contentType)
            );

            var error = DocumentErrors.FileNameRequired();
            Assert.AreEqual(error.Code, ex.ErrorCode);
        }

        [TestMethod]
        public void Validate_Should_ReturnError_When_ContentType_IsEmpty()
        {
            var ownerId = Guid.NewGuid();

            var ex = Assert.ThrowsException<DomainException>(() =>
                 CreateDummyFileWithNullProps(fileName: "file.txt")
            );

            var error = DocumentErrors.ContentTypeRequired();
            Assert.AreEqual(error.Code, ex.ErrorCode);
        }

        [TestMethod]
        public void Validate_Should_ReturnError_When_FileInfo_IsNull()
        {
            var ownerId = Guid.NewGuid();


            var ex = Assert.ThrowsException<DomainException>(() =>
                new Document(
                _title,
                _description,
                null,
                DocumentAccessType.Private,
                Guid.CreateVersion7(),
                Encoding.UTF8.GetBytes("Hello world")
            )
            );

            var error = DocumentErrors.FileSizeRequired();
            Assert.AreEqual(error.Code, ex.ErrorCode);
        }
        [TestMethod]
        public void Validate_Should_ReturnError_When_FileContent_IsEmpty()
        {
            var ownerId = Guid.NewGuid();


            var ex = Assert.ThrowsException<DomainException>(() =>
                new Document(
                _title,
                _description,
                null,
                DocumentAccessType.Private,
                Guid.CreateVersion7(),
                []
            )
            );

            var error = DocumentErrors.FileContentRequired();
            Assert.AreEqual(error.Code, ex.ErrorCode);
        }

        [TestMethod]
        public void Validate_Should_ReturnError_When_OwnerId_IsEmpty()
        {
            var ex = Assert.ThrowsException<DomainException>(() =>
                CreateDocument(ownerId: Guid.Empty)
            );

            var error = DocumentErrors.OwnerIdRequired();
            Assert.AreEqual(error.Code, ex.ErrorCode);
        }

        [TestMethod]
        public void ShareWith_Should_AddShare()
        {
            var doc = CreateDocument();
            var userId = CreateUserId();

            doc.ShareWith(userId, Permission.Read);

            Assert.AreEqual(1, doc.Shares.Count);
            Assert.AreEqual(userId, doc.Shares.First().SharedWithUserId);
        }

        [TestMethod]
        public void ShareWith_Should_ReturnError_When_SharingWithOwner()
        {
            var ownerId = CreateUserId();
            var doc = CreateDocument(ownerId: ownerId);

            var ex = Assert.ThrowsException<DomainException>(() =>
                doc.ShareWith(ownerId, Permission.Read));

            var error = DocumentErrors.SharingWithOwnerNotAllowed();
            Assert.AreEqual(error.Code, ex.ErrorCode);
        }

        [TestMethod]
        public void ShareWith_Should_ReturnError_When_AlreadyShared()
        {
            var userId = CreateUserId();
            var doc = CreateDocument();

            doc.ShareWith(userId, Permission.Read);

            var ex = Assert.ThrowsException<DomainException>(() =>
                doc.ShareWith(userId, Permission.Read));

            var error = DocumentErrors.AlreadyShared(userId);
            Assert.AreEqual(error.Code, ex.ErrorCode);
        }

        [TestMethod]
        public void ChangeSharePermission_Should_UpdatePermission()
        {
            var ownerId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var doc = CreateDocument(ownerId: ownerId);

            doc.ShareWith(userId, Permission.Read);
            doc.ChangeSharePermission(userId, Permission.Write);

            Assert.AreEqual(Permission.Write, doc.Shares.First().Permission);
        }

        [TestMethod]
        public void ChangeSharePermission_Should_ReturnError_When_NotShared()
        {
            var ownerId = Guid.NewGuid();
            var doc = CreateDocument(ownerId: ownerId);

            var userId = Guid.NewGuid();

            var ex = Assert.ThrowsException<DomainException>(() =>
                doc.ChangeSharePermission(userId, Permission.Read));

            var error = DocumentErrors.NotSharedWithUser(userId);
            Assert.AreEqual(error.Code, ex.ErrorCode);
        }

        [TestMethod]
        public void RevokeAccess_Should_RemoveShare()
        {
            var ownerId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var doc = CreateDocument();

            doc.ShareWith(userId, Permission.Read);

            doc.RevokeAccess(userId);

            Assert.AreEqual(0, doc.Shares.Count);
        }

        [TestMethod]
        public void RevokeAccess_Should_ReturnError_When_UserNotShared()
        {
            var doc = CreateDocument();

            var userId = Guid.NewGuid();

            var ex = Assert.ThrowsException<DomainException>(() =>
                doc.RevokeAccess(userId));

            var error = DocumentErrors.NotSharedWithUser(userId);
            Assert.AreEqual(error.Code, ex.ErrorCode);
        }

        [TestMethod]
        public void UpdateDocumentAccessType_Should_Update_When_Different()
        {
            var doc = CreateDocument();

            doc.UpdateDocumentAccessType(DocumentAccessType.Public);

            Assert.AreEqual(DocumentAccessType.Public, doc.DocumentAccessType);
        }

        [TestMethod]
        public void UpdateDocumentAccessType_Should_DoNothing_When_Same()
        {
            var doc = CreateDocument();

            doc.UpdateDocumentAccessType(DocumentAccessType.Private);

            Assert.AreEqual(DocumentAccessType.Private, doc.DocumentAccessType);
        }

        [TestMethod]
        public void AddTags_Should_Add_NewTags()
        {
            var doc = CreateDocument();

            var tag1 = CreateTag("#tag1");
            var tag2 = CreateTag("#tag2");

            doc.AddTags(new[] { tag1, tag2 });

            Assert.AreEqual(2, doc.Tags.Count);
        }

        [TestMethod]
        public void AddTags_Should_Not_Add_Duplicated_Tags()
        {
            var doc = CreateDocument();

            var tag1 = CreateTag("#tag1");

            doc.AddTags(new[] { tag1, tag1 });

            Assert.AreEqual(1, doc.Tags.Count);
        }

        [TestMethod]
        public void RemoveTag_Should_Remove_ExistingTag()
        {
            var doc = CreateDocument();

            var tag = CreateTag("#test");
            doc.AddTags(new[] { tag });

            doc.RemoveTag(tag.Id);

            Assert.AreEqual(0, doc.Tags.Count);
        }

        [TestMethod]
        public void RemoveTag_Should_ReturnError_When_NotFound()
        {
            var doc = CreateDocument();

            var ex = Assert.ThrowsException<DomainException>(() =>
                doc.RemoveTag(Guid.NewGuid()));

            var error = DocumentErrors.TagNotFound();
            Assert.AreEqual(error.Code, ex.ErrorCode);
        }

        [TestMethod]
        public void UpdateMetadata_Should_Update_Title_And_Description()
        {
            var doc = CreateDocument();

            doc.UpdateMetadata("new title", "new desc");

            Assert.AreEqual("new title", doc.Title);
            Assert.AreEqual("new desc", doc.Description);
        }

        [TestMethod]
        public void UpdateMetadata_Should_ReturnError_When_Title_Empty()
        {
            var doc = CreateDocument();

            var ex = Assert.ThrowsException<DomainException>(() =>
                doc.UpdateMetadata("", "desc"));

            var error = DocumentErrors.TitleRequired();
            Assert.AreEqual(error.Code, ex.ErrorCode);
        }

    }
}
