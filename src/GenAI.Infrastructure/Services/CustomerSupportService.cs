using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GenAI.Application.Interfaces;
namespace GenAI.Infrastructure.Services
{
    public class CustomerSupportService : ICustomerSupportService
    {
        private readonly IContextProvider _contextProvider;
       // private readonly IChatService _chatService;
        private readonly IForexChatService _forexChatService;
        private readonly IForexPromptBuilder _forexPromptBuilder;

        public CustomerSupportService(
            IContextProvider contextProvider,
            IForexChatService forexChatService,
            IForexPromptBuilder forexPromptBuilder)
        {
            _contextProvider = contextProvider;
            _forexChatService = forexChatService;
            _forexPromptBuilder = forexPromptBuilder;
        }

        public async Task<string> GetResponseAsync(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException(
                    "Customer message cannot be empty.",
                    nameof(message));

            var context = await _contextProvider.GetContextAsync(message);

            var systemPrompt = _forexPromptBuilder.BuildSystemPrompt(context);

            return await _forexChatService.GetResponseAsync(
                message,
                systemPrompt);
        }
    }
}
