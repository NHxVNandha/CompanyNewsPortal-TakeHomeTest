using System.Text.Json.Serialization;

namespace CompanyNewsPortal.Models
{
    public class NewsDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("summary")]
        public string? Summary { get; set; }

        [JsonPropertyName("publishDate")]
        public DateTime PublishDate { get; set; }

        [JsonPropertyName("content")]
        public string? Content { get; set; }
    }
}
