using System.Text.Json.Serialization;

namespace BTKAkademiAi.WebUI.Dtos.TavilyDtos
{
    public class TavilyResponseDto
    {
        [JsonPropertyName("answer")]
        public string? Answer { get; set; }

        [JsonPropertyName("results")]
        public List<TavilyResultDto> Results { get; set; } = new();
    }

    public class TavilyResultDto
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }

        [JsonPropertyName("content")]
        public string? Content { get; set; }

        [JsonPropertyName("score")]
         public double Score { get; set; }
    }

    public class TavilySearchViewModel
    {
        public string? Question { get; set; }
        public string? Answer { get; set; }
        public List<TavilyResultDto> Sources { get; set; } = new();
        public string? Error { get; set; }
    }
}