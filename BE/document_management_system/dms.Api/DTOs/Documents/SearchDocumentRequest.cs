namespace dms.Api.DTOs.Documents
{
    public class SearchDocumentRequest
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Tag { get; set; }
        public string? ContentType { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
