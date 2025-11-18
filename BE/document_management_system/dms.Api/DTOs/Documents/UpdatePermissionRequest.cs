using System.ComponentModel.DataAnnotations;
using dms.Contracts.Enums;

namespace dms.Api.DTOs.Documents
{
    public class UpdatePermissionRequest
    {
        [Required(ErrorMessage = "Permission is required")]
        public Permission Permission { get; set; }
    }
}
