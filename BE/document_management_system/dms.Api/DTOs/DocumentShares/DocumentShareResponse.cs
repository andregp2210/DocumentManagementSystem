namespace dms.Api.DTOs.DocumentShares
{
    public class DocumentShareResponse
    {
        public Guid Id { get; set; }
        public Guid SharedWithUserId { get; set; }
        public string SharedWithUserName { get; set; } = string.Empty;
        public string Permission { get; set; } = string.Empty;
        public DateTime SharedAt { get; set; }
    }
}
