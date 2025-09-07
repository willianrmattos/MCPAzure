using System.ComponentModel;
using System.Text.Json;
using System.Text;
using MCP.Server.Api.Dtos;
using ModelContextProtocol.Server;

namespace MCP.Server.Api.Tools
{
    [McpServerToolType]
    public class DocumentoTools
    {
        private readonly HttpClient _httpClient;
        private readonly string _searchServiceName;
        private readonly string _indexName;
        private readonly string _apiKey;

        public DocumentoTools(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _searchServiceName = configuration["SearchAI:SearchServiceName"];
            _indexName = configuration["SearchAI:IndexName"];
            _apiKey = configuration["SearchAI:ApiKey"];
        }

        [McpServerTool, Description("Realiza uma busca textual na base indexada, retornando resultados relevantes")]
        public async Task<List<string>> SearchAsync(string query)
        {
            var url = $"https://{_searchServiceName}.search.windows.net/indexes/{_indexName}/docs" +
                        $"?api-version=2023-11-01&search={Uri.EscapeDataString(query)}";

            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("api-key", _apiKey);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var resultado = JsonSerializer.Deserialize<BuscaDto>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            var dados = resultado?.Value ?? new List<DocumentoDto>();

            return dados.Select(s => s.Content).ToList();
        }
    }
}
