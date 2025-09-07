using MCP.Client.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MCP.Client.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IMCPClient _mCPClient;

        public ChatController(IMCPClient mCPClient)
        {
            _mCPClient = mCPClient;
        }

        [HttpPost("assistente")]
        public async Task<IActionResult> ChatAsync([FromBody] string mensagem)
        { 
            var resposta = await _mCPClient.ChatAsync(mensagem);
            return Ok(new { response = resposta });
        }
    }
}
