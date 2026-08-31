# Bilingual Voice Translator - Architecture Design

## Overview

The Bilingual Voice Translator is designed with a modular, layered architecture to support voice input processing, translation, and voice synthesis in Traditional Chinese and English.

## System Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    REST API Layer (BVT.API)                │
│  POST /api/translate/voice  POST /api/translate/text      │
└───────────────────────┬─────────────────────────────────────┘
                        │
┌───────────────────────▼─────────────────────────────────────┐
│                 Core Orchestrator (BVT.Core)               │
│          BilingualTranslator - Main Entry Point            │
└───────────────────────┬─────────────────────────────────────┘
                        │
        ┌───────────────┼───────────────┐
        │               │               │
        ▼               ▼               ▼
   ┌──────────┐  ┌──────────┐  ┌──────────┐
   │  Speech  │  │ Language │  │   Text   │
   │ Service  │  │Detection │  │  Convert │
   │(STT/TTS) │  │& Translate  │ & Parse  │
   │BVT.Speech│  │BVT.Trans│  │  BVT.Core │
   └──────────┘  └──────────┘  └──────────┘
        │               │               │
        └───────────────┼───────────────┘
                        │
                        ▼
        ┌──────────────────────────┐
        │   Audio I/O Module       │
        │    (BVT.Audio)           │
        │ Recording • Playback     │
        └──────────────────────────┘
```

## Module Responsibilities

### 1. BVT.Core
**Main orchestrator and coordination logic**

- `BilingualTranslator`: Main class managing the translation workflow
- `LanguageDetector`: Identifies if input is Chinese or English
- `TranslationEngine`: Coordinates translation requests
- Models: `TranslationRequest`, `TranslationResult`, `AudioMetadata`

### 2. BVT.Audio
**Audio input/output management**

- `AudioRecorder`: Captures voice input from microphone
- `AudioPlayer`: Plays translated voice output
- `AudioProcessor`: Processes audio for transmission
- Formats: WAV, MP3, OGG support
- Sample rates: 16kHz, 44.1kHz, 48kHz

### 3. BVT.Translation
**Language translation service**

- `TranslationService`: Calls external translation APIs
- `GoogleTranslateProvider`: Google Cloud Translation integration
- `AzureTranslateProvider`: Azure Translator integration
- `LocalTranslationEngine`: Optional offline translation
- Handles: Chinese ↔ English bidirectional translation

### 4. BVT.SpeechService
**Speech-to-Text and Text-to-Speech**

- `SpeechToTextService`: Converts audio → text
- `TextToSpeechService`: Converts text → audio
- `AzureSpeechProvider`: Azure Speech Services integration
- `GoogleSpeechProvider`: Google Cloud Speech integration
- Voice options: Multiple natural-sounding voices per language

### 5. BVT.API
**REST API endpoints and controllers**

- `TranslateController`: Main translation endpoints
- `AudioController`: Audio upload/download endpoints
- `HealthController`: Service health monitoring
- Request/Response DTOs for data transfer

## Data Flow

### Voice Translation Flow

```
1. User Input (Voice Message)
   ↓
2. Audio Recording [BVT.Audio]
   - Microphone capture
   - Buffer management
   - Audio validation
   ↓
3. Speech-to-Text [BVT.SpeechService]
   - Send audio to STT service
   - Receive transcribed text
   - Store original text
   ↓
4. Language Detection [BVT.Core]
   - Detect source language
   - Determine target language
   ↓
5. Translation [BVT.Translation]
   - Query translation API
   - Receive translated text
   - Cache result
   ↓
6. Text-to-Speech [BVT.SpeechService]
   - Convert translated text → speech
   - Select appropriate voice
   - Receive audio file
   ↓
7. Output Delivery [BVT.API]
   - Return both text and audio
   - Stream audio or provide URL
   ↓
8. User Output (Text + Voice)
```

## Technology Stack

### Runtime
- **.NET 6.0+**: Cross-platform runtime
- **C# 10+**: Modern language features

### Speech Services
- **Microsoft Cognitive Services**: Azure Speech
- **Google Cloud Speech**: Alternative provider

### Translation APIs
- **Google Cloud Translation**: Primary translation
- **Azure Translator**: Fallback service

### Audio Libraries
- **NAudio**: Audio playback, recording, format conversion
- **FFmpeg.NET**: Advanced audio processing (optional)

### Web Framework
- **ASP.NET Core 6.0**: REST API host
- **Swagger/OpenAPI**: API documentation

### Testing
- **xUnit**: Unit testing framework
- **Moq**: Mocking library
- **FluentAssertions**: Assertion library

### Logging & Monitoring
- **Serilog**: Structured logging
- **Application Insights**: Monitoring (optional)

## Configuration Management

```
appsettings.json
├── SpeechService
│   ├── Provider: "Azure" | "Google"
│   ├── ApiKey: {key}
│   ├── Region: {region}
│   └── Languages: ["zh-CN", "en-US"]
├── Translation
│   ├── Provider: "Google" | "Azure"
│   ├── ApiKey: {key}
│   └── Credentials: {auth}
└── Audio
    ├── SampleRate: 16000
    ├── Channels: 1
    └── MaxDuration: 300
```

## Error Handling Strategy

- **Resilience**: Retry logic with exponential backoff
- **Fallback**: Multiple provider support for failover
- **Logging**: Comprehensive error tracking via Serilog
- **Validation**: Input validation at API boundaries
- **Graceful Degradation**: Partial results when services fail

## Deployment Architecture

```
┌──────────────────────────────────────┐
│     Docker Container (Optional)      │
│  ┌──────────────────────────────┐   │
│  │   BVT.API (ASP.NET Core)     │   │
│  │  ┌────────────────────────┐  │   │
│  │  │ Dependencies Injected:  │  │   │
│  │  │ - BVT.Core             │  │   │
│  │  │ - BVT.Audio            │  │   │
│  │  │ - BVT.Translation      │  │   │
│  │  │ - BVT.SpeechService    │  │   │
│  │  └────────────────────────┘  │   │
│  └──────────────────────────────┘   │
│              ↓                       │
│  External Service Calls:            │
│  - Azure Speech API                 │
│  - Google Cloud Translation         │
│  - Storage (Azure Blob, S3)         │
└──────────────────────────────────────┘
```

## Security Considerations

1. **API Key Management**: Environment variables, Azure Key Vault
2. **Audio Encryption**: TLS for transit, encryption at rest
3. **CORS**: Configured for allowed origins
4. **Authentication**: JWT or OAuth2 support (future)
5. **Rate Limiting**: Prevent abuse
6. **Input Validation**: Sanitize all inputs

## Performance Optimization

1. **Caching**: Cache frequent translations
2. **Async/Await**: Non-blocking operations
3. **Connection Pooling**: Reuse HTTP connections
4. **Audio Compression**: Reduce bandwidth
5. **Parallel Processing**: Process multiple requests concurrently
