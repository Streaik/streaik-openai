# streaik-openai

Shared .NET models for OpenAI-style APIs. This library covers model listings, embeddings, images, audio and realtime payloads. The chat protocols live in [streaik-chat-completions](https://github.com/Streaik/streaik-chat-completions) and [streaik-responses](https://github.com/Streaik/streaik-responses).

## Example embedding request

```json
{
  "model": "text-embedding-3-small",
  "input": "Say hi"
}
```
