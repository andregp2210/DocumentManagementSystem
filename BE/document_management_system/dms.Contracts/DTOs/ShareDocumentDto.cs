using System.Text.Json.Serialization;
using dms.Contracts.Enums;

namespace dms.Contracts.DTOs
{
    public class ShareDocumentDto
    {
        public Guid UserId { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Permission Permission { get; set; }
    }
}
