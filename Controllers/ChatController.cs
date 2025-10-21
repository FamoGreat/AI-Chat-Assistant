using AIChatbotApi.Models;
using AIChatbotApi.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace AIChatbotApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ChatController : ControllerBase
{
    private readonly ILogger<ChatController> _logger;
    private readonly IOpenAIService _openAIService;

    public ChatController(ILogger<ChatController> logger, IOpenAIService openAIService)
    {
        _logger = logger;
        _openAIService = openAIService;
    }

    [HttpPost]
    public async Task<ActionResult<ChatResponse>> ProcessChat([FromBody] ChatRequest request)
    {
        try
        {
            var response = await _openAIService.ProcessChatAsync(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat request");
            return StatusCode(500, new { error = "An error occurred while processing your request" });
        }
    }

    [HttpPost("stream")]
    public async Task<ActionResult<ChatResponse>> ProcessChatStream([FromBody] ChatRequest request)
    {
        try
        {
            var response = await _openAIService.ProcessChatStreamAsync(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing stream chat request");
            return StatusCode(500, new { error = "An error occurred while processing your request" });
        }
    }

    [HttpPost("stream-live")]
    public async IAsyncEnumerable<string> StreamChatLive([FromBody] ChatRequest request)
    {
        await foreach (var chunk in _openAIService.StreamChatAsync(request))
        {
            yield return chunk;
        }
    }
}
