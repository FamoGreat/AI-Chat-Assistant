using AIChatbotApi.Models;

namespace AIChatbotApi.Services.IServices;

public interface IOpenAIService
{
    Task<ChatResponse> ProcessChatAsync(ChatRequest request);
    Task<ChatResponse> ProcessChatStreamAsync(ChatRequest request);
    IAsyncEnumerable<string> StreamChatAsync(ChatRequest request);
}
