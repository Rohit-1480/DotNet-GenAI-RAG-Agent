#pragma warning disable OPENAI001

using System;
using System.Threading.Tasks;
using Azure.Identity;
using GenAI.Application.Interfaces;
using OpenAI.Responses;
using System.ClientModel.Primitives;
namespace GenAI.Infrastructure.AI
{
    public class AzureOpenAIChatService : IAzureOpenAIChatService
    {
        //private readonly ResponsesClient _client;

        //public AzureOpenAIChatService(string endpoint, string apiKey)
        //{
        //    var credential = new AzureKeyCredential(apiKey);
        //    _client = new ResponsesClient(new Uri(endpoint), credential);
        //}

        //public async Task<string> GetResponseAsync(
        //    string message,
        //    string? systemPrompt)
        //{
        //    if (string.IsNullOrWhiteSpace(message))
        //        throw new ArgumentException(
        //            "Message cannot be empty.", nameof(message));

        //    if (string.IsNullOrWhiteSpace(systemPrompt))
        //        throw new ArgumentException(
        //            "System prompt cannot be empty.", nameof(systemPrompt));

        //    var response = await _client.CreateResponseAsync(
        //        "gpt-5.2",
        //        [
        //            ResponseItem.CreateSystemMessageItem(systemPrompt),
        //                ResponseItem.CreateUserMessageItem(message)
        //        ]);

        //    return response.Value.GetOutputText();
        //}
        private readonly ResponsesClient _client;
        private readonly IPromptBuilder _promptBuilder;

        public AzureOpenAIChatService(string endpoint,string deploymentName, IPromptBuilder promptBuilder)
        {
            var tokenPolicy = new BearerTokenPolicy(
                new DefaultAzureCredential(),
                "https://ai.azure.com/.default");

            _client = new ResponsesClient(tokenPolicy,
                new ResponsesClientOptions
                {
                    Endpoint = new Uri(endpoint)
                });

            _deploymentName = deploymentName;
            _promptBuilder = promptBuilder;
        }

        private readonly string _deploymentName;

        public async Task<string> GetResponseAsync(string message,string? context)
        {
            var response = await _client.CreateResponseAsync(
                _deploymentName,
                [
                    ResponseItem.CreateSystemMessageItem(
                        _promptBuilder.BuildSystemPrompt(context)),
                    ResponseItem.CreateUserMessageItem(message)
                ]);

            return response.Value.GetOutputText();
        }
    }
}
