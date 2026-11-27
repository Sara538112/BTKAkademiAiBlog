using Microsoft.AspNetCore.SignalR;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Concurrent;

namespace BTKAkademiAi.WebUI.Hubs{

    public class ChatHub : Hub{
        private static readonly ConcurrentDictionary<string , List<object>> _histories;

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public ChatHub (IHttpClientFactory httpClientFactory ,IConfiguration configuration){
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }
        public override Task OnConnectedAsync()
        {
            _histories[Context.ConnectionId] = new List<object>();
            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            _histories.TryRemove(Context.ConnectionId, out _);
            return base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message) || message.Length > 2000)
                return;

            var history = _histories.GetOrAdd(Context.ConnectionId, _ => new List<object>());
            List<object> snapshot;

            lock (history)
            {
                history.Add(new { role = "user", parts = new[] { new { text = message } } });
                snapshot = history.TakeLast(20).ToList(); // son 20 mesaj
            }

            await Clients.Caller.SendAsync("ReceiveTyping", true);

            string reply;
            try
            {
                reply = await AskGeminiAsync(snapshot);
                lock (history)
                {
                    history.Add(new { role = "model", parts = new[] { new { text = reply } } });
                }
            }
            catch (Exception ex)
            {
                reply = "Üzgünüm, bir hata oluştu: " + ex.Message;
            }

            await Clients.Caller.SendAsync("ReceiveTyping", false);
            await Clients.Caller.SendAsync("ReceiveMessage", "AI", reply);

    }

    private async Task<string> AskGeminiAsync(List<object> contents)
        {
            var apiKey = _configuration["Gemini:ApiKey"];
            var modelName = _configuration["Gemini:Model"] ?? "gemini-2.5-flash";

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("x-goog-api-key", apiKey);

            var body = new
            {
                system_instruction = new
                {
                    parts = new[]
                    {
                        new { text = "You are a helpful assistant for the BTK Akademi blog. Answer in the same language as the user, clearly and concisely." }
                    }
                },
                contents,
                generationConfig = new { temperature = 0.5 }
            };

            var json = JsonSerializer.Serialize(body);
            var response = await client.PostAsync(
                $"https://generativelanguage.googleapis.com/v1beta/models/{modelName}:generateContent",
                new StringContent(json, Encoding.UTF8, "application/json"));

            var responseString = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
                throw new Exception($"Gemini hatası ({(int)response.StatusCode})");

            var result = JsonSerializer.Deserialize<GeminiResponse>(responseString);
            return result?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text?.Trim()
                   ?? "Boş yanıt döndü.";
        }

        private class GeminiResponse
        {
            [JsonPropertyName("candidates")] public List<Candidate>? Candidates { get; set; }
        }
        private class Candidate
        {
            [JsonPropertyName("content")] public Content? Content { get; set; }
        }
        private class Content
        {
            [JsonPropertyName("parts")] public List<Part>? Parts { get; set; }
        }
        private class Part
        {
            [JsonPropertyName("text")] public string? Text { get; set; }
        }
    }
}