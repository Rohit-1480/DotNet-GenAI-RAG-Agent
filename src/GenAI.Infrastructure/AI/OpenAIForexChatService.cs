#pragma warning disable OPENAI001
using System;
using System.Threading.Tasks;
using GenAI.Application.Interfaces;
using OpenAI.Responses;

namespace GenAI.Infrastructure.AI
{
    public class OpenAIForexChatService : IForexChatService
    {
        private readonly ResponsesClient _client;

        public OpenAIForexChatService(string apiKey)
        {
            _client = new ResponsesClient(apiKey);
        }

        public async Task<string> GetResponseAsync(
            string message,
            string? systemPrompt)
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException(
                    "Message cannot be empty.", nameof(message));

            if (string.IsNullOrWhiteSpace(systemPrompt))
                throw new ArgumentException(
                    "System prompt cannot be empty.", nameof(systemPrompt));

            var response = await _client.CreateResponseAsync(
                "gpt-5.2",
                [
                    ResponseItem.CreateSystemMessageItem(systemPrompt),
                    ResponseItem.CreateUserMessageItem(message)
                ]);

            return response.Value.GetOutputText();
        }
    }
}
