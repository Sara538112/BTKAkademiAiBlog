using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace BTKAkademiAi.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminElevenLabsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AdminElevenLabsController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Generate(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return BadRequest("Lütfen seslendirilecek metni girin.");
            }

            var apiKey = _configuration["ElevenLabs:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return StatusCode(500, "ElevenLabs API anahtarı bulunamadı.");
            }

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("xi-api-key", apiKey);

            var voicesResponse = await client.GetAsync("https://api.elevenlabs.io/v1/voices");
            if (!voicesResponse.IsSuccessStatusCode)
            {
                var error = await voicesResponse.Content.ReadAsStringAsync();
                return StatusCode((int)voicesResponse.StatusCode, error);
            }

            var voicesJson = await voicesResponse.Content.ReadAsStringAsync();
            using var voicesDocument = JsonDocument.Parse(voicesJson);
            var voices = voicesDocument.RootElement.GetProperty("voices");

            if (voices.GetArrayLength() == 0)
            {
                return BadRequest("ElevenLabs hesabında kullanılabilir bir ses bulunamadı.");
            }

            var selectedVoice = voices[0];
            foreach (var voice in voices.EnumerateArray())
            {
                var name = voice.GetProperty("name").GetString();
                if (name?.Contains("natural", StringComparison.OrdinalIgnoreCase) == true)
                {
                    selectedVoice = voice;
                    break;
                }
            }

            var voiceId = selectedVoice.GetProperty("voice_id").GetString();
            if (string.IsNullOrWhiteSpace(voiceId))
            {
                return BadRequest("Seçilen sesin Voice ID bilgisi bulunamadı.");
            }

            var content = new StringContent(
                JsonSerializer.Serialize(new
                {
                    text,
                    model_id = "eleven_multilingual_v2"
                }),
                Encoding.UTF8,
                "application/json");

            var url = $"https://api.elevenlabs.io/v1/text-to-speech/{Uri.EscapeDataString(voiceId)}";
            var response = await client.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, error);
            }

            var audio = await response.Content.ReadAsByteArrayAsync();
            return File(audio, "audio/mpeg");
        }
    }
}