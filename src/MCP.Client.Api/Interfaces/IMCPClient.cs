namespace MCP.Client.Api.Interfaces
{
    public interface IMCPClient
    {
        Task<string> ChatAsync(string mensagem);
    }
}
