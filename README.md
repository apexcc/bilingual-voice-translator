# Bilingual Voice Translator

A C# framework for translating voice messages between Traditional Chinese and English with text and voice output.

## Features

- **Voice Input Processing**: Capture and process voice messages
- **Language Detection**: Automatically detect language (Traditional Chinese or English)
- **Neural Translation**: Translate between Traditional Chinese ↔ English
- **Voice Synthesis**: Generate translated voice output
- **Bilingual Support**: Traditional Chinese (繁體中文) and English

## Architecture

```
Input (Voice)
    ↓
[Step 1] Speech-to-Text (STT)
    ↓
[Step 2] Language Detection & Translation
    ↓
[Step 3] Text-to-Speech (TTS)
    ↓
Output (Text + Voice)
```

## Project Structure

```
bilingual-voice-translator/
├── src/
│   ├── BVT.Core/                 # Core translation engine
│   ├── BVT.Audio/                # Audio processing (input/output)
│   ├── BVT.Translation/          # Translation logic
│   ├── BVT.SpeechService/        # Speech-to-Text & Text-to-Speech
│   └── BVT.API/                  # REST API endpoints
├── tests/
│   ├── BVT.Core.Tests/
│   ├── BVT.Audio.Tests/
│   └── BVT.SpeechService.Tests/
├── docs/                          # Documentation
├── examples/                       # Usage examples
└── bilingual-voice-translator.sln # Visual Studio solution
```

## Getting Started

### Prerequisites

- .NET 6.0 or higher
- Visual Studio 2022 / Visual Studio Code
- Windows, macOS, or Linux

### Installation

1. Clone the repository:
```bash
git clone https://github.com/apexcc/bilingual-voice-translator.git
cd bilingual-voice-translator
```

2. Restore NuGet packages:
```bash
dotnet restore
```

3. Build the project:
```bash
dotnet build
```

## Dependencies

- **Microsoft.CognitiveServices.Speech**: Azure Speech Services (Speech-to-Text & Text-to-Speech)
- **Google.Cloud.Translation.V3**: Google Cloud Translation API
- **NAudio**: Audio playback and recording
- **Serilog**: Structured logging

## Usage

### Basic Example

```csharp
using BVT.Core;
using BVT.Audio;
using BVT.SpeechService;

// Initialize translator
var translator = new BilingualTranslator(config);

// Record voice input
var audioPath = await AudioRecorder.RecordAsync(duration: 10);

// Process and translate
var result = await translator.TranslateVoiceAsync(audioPath);

// Output
Console.WriteLine($"Original: {result.OriginalText}");
Console.WriteLine($"Translated: {result.TranslatedText}");
await AudioPlayer.PlayAsync(result.TranslatedAudioPath);
```

## Configuration

See `docs/CONFIGURATION.md` for detailed setup instructions.

## License

MIT License - See LICENSE file for details

## Contributing

Contributions are welcome! Please read CONTRIBUTING.md for guidelines.

## Roadmap

- [ ] Core STT/TTS integration
- [ ] Translation engine implementation
- [ ] REST API endpoints
- [ ] Web UI dashboard
- [ ] Multi-language support extension
- [ ] Performance optimization
- [ ] Docker containerization
