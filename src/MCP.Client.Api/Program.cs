using Azure.AI.OpenAI;
using Azure;
using MCP.Client.Api.Clients;
using MCP.Client.Api.Interfaces;
using Microsoft.Extensions.AI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddChatClient(services =>
new ChatClientBuilder(
        new AzureOpenAIClient(
            new Uri(builder.Configuration["OpenAI:Uri"]),
            new AzureKeyCredential(builder.Configuration["OpenAI:KeyCredential"])
).GetChatClient(builder.Configuration["OpenAI:ChatClient"])
.AsIChatClient()
)
    .UseFunctionInvocation()
.Build());

builder.Services.AddScoped<IMCPClient, MCPClient>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
