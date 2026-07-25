# Neura

[فارسی 🇮🇷](README.fa.md) | English

A lightweight Windows desktop chat client (WinForms, .NET 9) that talks to LLMs through the [Groq API](https://console.groq.com) (OpenAI-compatible).

<p align="center">
  <!-- Add a screenshot here, e.g.: -->
  <!-- <img src="docs/screenshot.png" width="600"> -->
</p>

## Features

- 🔑 Bring your own Groq API key — validated on login and stored encrypted on disk (Windows DPAPI, tied to your Windows user account).
- 🤖 Automatically picks the best available model for your API key from a prioritized list (Llama 4, Llama 3.3, Qwen3, DeepSeek R1, Kimi K2, Mixtral, Gemma2, etc).
- 💬 Multiple chats: save, load, rename, pin, and delete conversations (stored as JSON in a local `Chats/` folder).
- 📤 Export any chat to a readable `.txt` file.
- 🌗 Dark / Light theme.
- 🌐 English / Persian (فارسی) UI, with automatic RTL layout for Persian.
- 🔁 Automatic retry on rate limiting (HTTP 429) and clear error messages for invalid keys, quota issues, or server errors.

## Requirements

- **Windows only** (uses WinForms + Windows DPAPI).
- [.NET 9 SDK](https://dotnet.microsoft.com/download) or later.
- A free [Groq API key](https://console.groq.com/keys).

## Getting an API Key

1. Go to [console.groq.com/keys](https://console.groq.com/keys) and sign up / log in.
2. Create a new API key.
3. Paste it into Neura's login screen — the app checks it's valid before continuing.

## Building & Running

```bash
git clone https://github.com/<your-username>/Neura.git
cd Neura
dotnet build
dotnet run --project Neura
```

Or simply open `Neura.sln` in Visual Studio 2022+ and press **F5**.

## How it works

- On first launch, Neura asks for your Groq API key and validates it against `GET /openai/v1/models`.
- The key is encrypted with Windows DPAPI (`CurrentUser` scope) and saved to `%AppData%\Neura\apikey.dat`. It never leaves your machine except as a Bearer token sent directly to Groq's API.
- Chats are saved as JSON files under the app's `Chats/` folder next to the executable, so you can back them up or move them between machines (same account) easily.
- The app trims older, non-pinned messages once a conversation grows past 20 messages, to keep requests within a reasonable context size. Pinned messages and the system prompt are never trimmed.

## Project Structure

```
Neura/
├── Neura.sln
└── Neura/
    ├── Program.cs           # Entry point, single-instance lock, routes to Login/Chat
    ├── LoginForm.cs          # API key entry + validation
    ├── ApiKeyManager.cs      # Encrypted local storage of the API key (DPAPI)
    ├── ChatForm.cs           # Main chat UI, message queue, theming, chat persistence
    └── Properties/
```

## Known Limitations

- The list of supported models in `ChatForm.cs` (`AvailableModels`) is hardcoded; if Groq deprecates or renames a model, you'll need to update this list manually.
- Windows-only — no macOS/Linux support since it relies on WinForms and DPAPI.

## Security Notes

- Your API key is encrypted at rest using Windows DPAPI, scoped to your Windows user account — it can only be decrypted by the same Windows user on the same machine.
- No API keys, secrets, or personal data are hardcoded in this repository.

## License

This project is licensed under the MIT License — see [LICENSE](LICENSE) for details.

## Contributing

Issues and pull requests are welcome. Please open an issue first for major changes so we can discuss what you'd like to do.
