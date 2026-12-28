
using System.Text;
using System.Text.Json;

namespace ProjectITI.Services
{
    public class AIService
    {
        private readonly IConfiguration _configuration;

        public AIService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<string> AskAsync(string productsData, string question)
        {
            string apiKey = _configuration["Gemini:ApiKey"]
                ?? throw new Exception("Gemini API Key is missing.");

            string model = _configuration["Gemini:ChatModel"]
                ?? throw new Exception("Gemini model is missing.");

            string Prompt = $"""
                You are a helpful assistant for a Product Management System.
                Answer the Question Using only the Product data provided below.
                If you cannot find the answer in the product data,
                say: "I could not find the answer in the product data."

                Product data:
                ----------------
                {productsData}
                ----------------

                Question:
                {question}
                """;

            using HttpClient client = new HttpClient();

            client.Timeout = TimeSpan.FromSeconds(60);

            client.DefaultRequestHeaders.Add("x-goog-api-key", apiKey);

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = Prompt }
                        }
                    }
                }
            };

            string json = JsonSerializer.Serialize(requestBody);

            using var content = new StringContent(
                json, Encoding.UTF8, "application/json"
            );

            var response = await client.PostAsync(
                $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent",
                content
            );

            string responseJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"Gemini Error: {response.StatusCode}\n{responseJson}"
                );
            }

            using JsonDocument document = JsonDocument.Parse(responseJson);

            string answer = document.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString() ?? "";

            return answer;
        }
    }
}
