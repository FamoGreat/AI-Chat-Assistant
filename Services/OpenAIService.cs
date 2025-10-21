using System.ClientModel;
using AIChatbotApi.Models;
using AIChatbotApi.Services.IServices;
using AIChatbotApi.Settings;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;

namespace AIChatbotApi.Services;

public class OpenAIService : IOpenAIService
{
    private readonly ChatClient _chatClient;
    private readonly ILogger<OpenAIService> _logger;

    public OpenAIService(OpenAIClient openAIClient, ILogger<OpenAIService> logger, IOptions<OpenAISettings> openAiSettings)
    {
        _chatClient = openAIClient.GetChatClient(openAiSettings.Value.Model);
        _logger = logger;
    }

    // Helper to build messages
    private List<ChatMessage> BuildMessages(string userQuestion)
    {
        return new List<ChatMessage>
        {
            new SystemChatMessage("You are a helpful assistant."),
            new AssistantChatMessage("Hello! How can I assist you today?"),
            new UserChatMessage(userQuestion)
        };
    }

    public async Task<ChatResponse> ProcessChatAsync(ChatRequest request)
    {
        var messages = BuildMessages(request.Question);
        ChatCompletion completion = await _chatClient.CompleteChatAsync(messages);
        return new ChatResponse { Answer = completion.Content[0].Text };
    }

     public async Task<ChatResponse> ProcessChatStreamAsync(ChatRequest request)
    {
        string finalAnswer = "";
        await foreach (var chunk in StreamChatAsync(request))
        {
            finalAnswer += chunk;
        }

        return new ChatResponse { Answer = finalAnswer };
    }

    public async IAsyncEnumerable<string> StreamChatAsync(ChatRequest request)
    {
        var messages = BuildMessages(request.Question);
        var completionUpdates = _chatClient.CompleteChatStreamingAsync(messages);

        await foreach (var update in completionUpdates)
        {
            if (update.ContentUpdate.Count > 0)
                yield return update.ContentUpdate[0].Text;
        }
    }
}
