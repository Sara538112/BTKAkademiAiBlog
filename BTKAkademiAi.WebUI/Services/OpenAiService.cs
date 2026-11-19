
using System.Text;
using System.Text.Json;
using System.Net.Http.Headers;

namespace BTKAkademiAi.WebUI.Services
{
    public class OpenAiService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public OpenAiService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<string> GenerateArticleAsync(string topic)
        {
            var client = _httpClientFactory.CreateClient();

            var apiKey = _configuration["OpenAI:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new Exception("OpenAI API key bulunamadı.");

            var requestBody = new
            {
                model = "gpt-4o-mini",
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = "Sen profesyonel bir makale yazarısın."
                    },
                    new
                    {
                        role = "user",
                        content = $"'{topic}' konusu hakkında giriş, gelişme ve sonuç içeren, " +
                                  "SEO uyumlu, akademik tonlu, minimum 1500 karakter uzunluğunda " +
                                  "detaylı bir makale yaz."
                    }
                },
                temperature = 0.7,
                max_tokens = 2000
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "https://api.openai.com/v1/chat/completions"
            );

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey);

            request.Content = content;

            var response = await client.SendAsync(request);

            var responseString =
                await response.Content.ReadAsStringAsync();

            response.EnsureSuccessStatusCode();

            using var doc = JsonDocument.Parse(responseString);

            return doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? string.Empty;
        }
    }
}
