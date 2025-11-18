using System.ComponentModel.DataAnnotations;
using dms.Contracts.Enums;

namespace dms.Api.DTOs.Documents
{
    public class UpdateDocumentRequest 
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(70, ErrorMessage = "Title cannot exceed 70 characters")]
        public string Title { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        public List<string> Tags { get; set; } = new();

        [Required(ErrorMessage = "Document access type is required")]
        public DocumentAccessType DocumentAccessType { get; set; }

        public string? SharesWithJson { get; set; }

        public IFormFile? File { get; set; }
    }
}
