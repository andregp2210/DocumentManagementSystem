using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;
using dms.Application.UseCases.Documents.Commands.CreateDocument;
using dms.Contracts.Enums;

namespace dms.Tests.Application.UseCases.Documents
{
    [TestClass]
    public class CreateDocumentHandlerTest
    {
        //private CreateDocumentHandler createDocumentHandler;

        //[TestInitialize]
        //public void Setup()
        //{
        //    createDocumentHandler = new CreateDocumentHandler();
        //}

        //[TestMethod]
        //public async Task Handler_Shoud_Create_Document()
        //{
        //    var command = new CreateDocumentCommand
        //    {
        //        Title = "Title",
        //        OwnerId = Guid.CreateVersion7(),
        //        Description = "Description",
        //        FileName = "FileName.txt",
        //        FileSizeBytes = 1000,
        //        ContentType = "application/pdf",
        //        DocumentAccessType = DocumentAccessType.Private,
        //    };
        //    var result = await createDocumentHandler.Handle(command, CancellationToken.None);
        //    Assert.IsNotNull(result);
        //    Assert.AreNotEqual(Guid.Empty, result);
        //}
    }
}
