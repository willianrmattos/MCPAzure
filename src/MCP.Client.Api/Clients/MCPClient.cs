using MCP.Client.Api.Interfaces;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using System.Text;

namespace MCP.Client.Api.Clients
{
    public class MCPClient : IMCPClient
    {
        private readonly string _sseServer;
        private readonly ILogger<MCPClient> _logger;
        private readonly IChatClient _chatClient;

        public MCPClient(ILogger<MCPClient> logger, IChatClient chatClient, IConfiguration configuration)
        {
            _logger = logger;
            _chatClient = chatClient;
            _sseServer = configuration["AppSettings:SseServer"] ?? string.Empty;
        }

        public async Task<string> ChatAsync(string mensagem)
        {
            if (string.IsNullOrEmpty(_sseServer))
                return string.Empty;

            var mcpClient = await McpClientFactory.CreateAsync(
                new SseClientTransport(
                    new SseClientTransportOptions
                    {
                        Endpoint = new Uri(_sseServer) // Servidor MCP
                    }
                )
            );

            var messages = new List<ChatMessage>
            {
                new ChatMessage(ChatRole.System,
                 "Você é um assistente educado e cordial que responde exclusivamente com base nas ferramentas disponíveis. " +
                 "Caso nenhuma dessas ferramentas seja acionada ou retorne um resultado, você deve responder de forma simpática: " +
                 "\"Desculpe, não encontrei essa informação com base nas fontes internas disponíveis.\" " +
                 "Você **não** deve usar conhecimento próprio ou qualquer fonte externa."
                )
            };

            messages.Add(new(ChatRole.User, mensagem));

            var tools = await mcpClient.ListToolsAsync();
            List<ChatResponseUpdate> updates = [];
            StringBuilder result = new StringBuilder();

            await foreach (var update in _chatClient.GetStreamingResponseAsync(
                messages,
                new()
                {
                    Tools = [.. tools],
                    ToolMode = ChatToolMode.RequireAny
                }
            ))
            {
                result.Append(update);
                updates.Add(update);
            }
            messages.AddMessages(updates);

            return result.ToString();
        }
    }
}
