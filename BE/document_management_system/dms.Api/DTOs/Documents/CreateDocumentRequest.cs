using System.ComponentModel.DataAnnotations;
using dms.Api.DTOs.DocumentShares;
using dms.Contracts.Enums;
using dms.Contracts.DTOs;

namespace dms.Api.DTOs.Documents
{
    public class CreateDocumentRequest
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(70, ErrorMessage = "Title cannot exceed 70 characters")]
        public string Title { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "File is required")]
        public IFormFile File { get; set; } = null!;

        public List<string> Tags { get; set; } = new();

        [Required(ErrorMessage = "Access type is required")]
        public DocumentAccessType DocumentAccessType { get; set; }
        public string? SharesWithJson { get; set; }
    }
}
