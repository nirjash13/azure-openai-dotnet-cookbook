# 01 — Basic chat completion

The "hello world" of Azure OpenAI in .NET 10, but written the way you'd actually ship it.

## Cost

~$0.003 per run on gpt-4o. Free tier: no.

## Run it

```bash
dotnet user-secrets init
dotnet user-secrets set "AzureOpenAI:Endpoint" "https://YOUR-RESOURCE.openai.azure.com/"
dotnet user-secrets set "AzureOpenAI:ApiKey" "YOUR-KEY"
dotnet user-secrets set "AzureOpenAI:DeploymentName" "gpt-4o"
dotnet run
```

## Why this matters

Three things trip up new Azure OpenAI users coming from the OpenAI SDK:

1. **Deployment name ≠ model name.** When you create a deployment in Azure AI Studio, you give it a custom name. That custom name is what you pass to `GetChatClient(...)`, not `gpt-4o`. The error message when you get this wrong is misleading.
2. **Endpoint format.** Must be `https://YOUR-RESOURCE.openai.azure.com/` — with the trailing slash, no path.
3. **API key vs Managed Identity.** API keys work for local dev. In production, switch to `DefaultAzureCredential` so secrets never live in config.

## Production checklist

- [ ] Replace `AzureKeyCredential` with `DefaultAzureCredential` and assign the `Cognitive Services OpenAI User` role to your app's managed identity
- [ ] Wrap the call in a Polly retry policy (Azure OpenAI returns 429s under load — exponential backoff with jitter)
- [ ] Capture `response.Value.Usage` and emit metrics (`prompt_tokens`, `completion_tokens`, `total_tokens`)
- [ ] Set a per-request timeout (`ClientOptions.NetworkTimeout`) — defaults are too generous for user-facing flows
