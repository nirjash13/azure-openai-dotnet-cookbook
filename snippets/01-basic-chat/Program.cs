using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;

// Recipe 01 — Basic chat completion against an Azure OpenAI deployment.
// FAILS WHEN: deployment name is wrong (Azure uses your custom name, not the model name).

var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .AddEnvironmentVariables()
    .Build();

var endpoint = config["AzureOpenAI:Endpoint"]
    ?? throw new InvalidOperationException("AzureOpenAI:Endpoint missing");
var apiKey = config["AzureOpenAI:ApiKey"]
    ?? throw new InvalidOperationException("AzureOpenAI:ApiKey missing");
var deployment = config["AzureOpenAI:DeploymentName"] ?? "gpt-4o";

var client = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(apiKey));
var chat = client.GetChatClient(deployment);

var response = await chat.CompleteChatAsync(
    new SystemChatMessage("You are a senior .NET architect. Reply in one sentence."),
    new UserChatMessage("Why does Azure OpenAI use a 'deployment name' instead of a model name?"));

Console.WriteLine(response.Value.Content[0].Text);

// Cost note: ~600 tokens at gpt-4o pricing ≈ $0.003 per run.
// In production: use DefaultAzureCredential() for managed identity, not API keys.
