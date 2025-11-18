using System.ComponentModel.DataAnnotations;
using dms.Contracts.DTOs;
using dms.Contracts.Enums;

namespace dms.Api.DTOs.Documents
{
    public class ShareDocumentRequest
    {
        [Required(ErrorMessage = "User List is required")]
        public List<ShareDocumentDto> SharesWith { get; set; } = new List<ShareDocumentDto>();
    }
}
