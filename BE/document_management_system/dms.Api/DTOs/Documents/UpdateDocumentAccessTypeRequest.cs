using System.ComponentModel.DataAnnotations;
using dms.Contracts.Enums;

namespace dms.Api.DTOs.Documents
{
    public class UpdateDocumentAccessTypeRequest
    {
        [Required(ErrorMessage = "Access type is required")]
        public DocumentAccessType DocumentAccessType { get; set; }
    }
}
