# Bilingual Voice Translator - Python Flask Version

A Flask-based web service for translating voice messages between Traditional Chinese and English.

## Features

✨ **Core Features**
- 🎤 Speech-to-Text Recognition (Traditional Chinese & English)
- 🌐 Bilingual Translation (中文 ↔ English)
- 🔊 Text-to-Speech Synthesis (Traditional Chinese & English)
- 🔄 End-to-End Voice Message Translation

## Architecture

```
┌─────────────────────────────────────────────────┐
│         Flask REST API Server                   │
├─────────────────────────────────────────────────┤
│                                                 │
│  ┌─────────────────────────────────────────┐  │
│  │  Voice Service (Speech Recognition)     │  │
│  │  - Google Cloud Speech-to-Text API      │  │
│  │  - Fallback: SpeechRecognition lib      │  │
│  └─────────────────────────────────────────┘  │
│                     ↓                           │
│  ┌─────────────────────────────────────────┐  │
│  │  Translation Service                    │  │
│  │  - Google Cloud Translation API         │  │
│  │  - Fallback: Dictionary-based           │  │
│  └─────────────────────────────────────────┘  │
│                     ↓                           │
│  ┌─────────────────────────────────────────┐  │
│  │  Text-to-Speech Service                 │  │
│  │  - Google Cloud TTS API                 │  │
│  │  - Fallback: pyttsx3                    │  │
│  └─────────────────────────────────────────┘  │
│                                                 │
└─────────────────────────────────────────────────┘
```

## Installation

### Prerequisites
- Python 3.8+
- pip package manager
- (Optional) Google Cloud credentials for production APIs

### Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/apexcc/bilingual-voice-translator.git
   cd bilingual-voice-translator
   git checkout python-flask-voice-translator
   ```

2. **Create virtual environment**
   ```bash
   python -m venv venv
   source venv/bin/activate  # On Windows: venv\Scripts\activate
   ```

3. **Install dependencies**
   ```bash
   pip install -r requirements.txt
   ```

4. **Configure environment variables**
   ```bash
   cp .env.example .env
   # Edit .env with your configuration
   ```

5. **Set up Google Cloud (Optional, for production)**
   ```bash
   export GOOGLE_APPLICATION_CREDENTIALS="path/to/credentials.json"
   ```

## Running the Application

```bash
python app.py
```

The server will start at `http://localhost:5000`

## API Endpoints

### 1. Health Check

**GET** `/health`

Check if the service is running.

```bash
curl http://localhost:5000/health
```

**Response:**
```json
{
  "status": "healthy",
  "service": "Bilingual Voice Translator"
}
```

### 2. Full Voice Translation

**POST** `/api/translate`

Translate a voice message end-to-end:
1. Recognize speech from audio
2. Translate to target language
3. Synthesize translated text to speech

**Request:**
```bash
curl -X POST http://localhost:5000/api/translate \
  -F "audio_file=@/path/to/audio.wav" \
  -F "source_language=en" \
  -F "target_language=zh"
```

**Parameters:**
- `audio_file` (required): Audio file (WAV, MP3, FLAC, OGG)
- `source_language` (required): `en` (English) or `zh` (Traditional Chinese)
- `target_language` (required): `en` (English) or `zh` (Traditional Chinese)

**Response:**
```json
{
  "success": true,
  "source_text": "Hello, how are you?",
  "source_language": "en",
  "translated_text": "你好，你好嗎？",
  "target_language": "zh",
  "translated_audio": "//NExAAKQACCIAP4/AEgAChQWFPf9/wDg+Pj4+Pz8/Pz8/P...",
  "confidence": 1.0
}
```

### 3. Speech Recognition Only

**POST** `/api/recognize`

Convert audio to text only.

**Request:**
```bash
curl -X POST http://localhost:5000/api/recognize \
  -F "audio_file=@/path/to/audio.wav" \
  -F "language=en"
```

**Parameters:**
- `audio_file` (required): Audio file
- `language` (required): `en` or `zh`

**Response:**
```json
{
  "success": true,
  "recognized_text": "Hello, how are you?",
  "language": "en",
  "confidence": 1.0
}
```

### 4. Text-to-Speech Synthesis

**POST** `/api/synthesize`

Convert text to audio only.

**Request:**
```bash
curl -X POST http://localhost:5000/api/synthesize \
  -H "Content-Type: application/json" \
  -d '{
    "text": "你好世界",
    "language": "zh"
  }'
```

**Parameters (JSON):**
- `text` (required): Text to convert
- `language` (required): `en` or `zh`

**Response:**
```json
{
  "success": true,
  "audio": "//NExAAKQACCIAP4/AEgAChQWFPf9/wDg+Pj4+Pz8/Pz8/P...",
  "language": "zh"
}
```

## Processing Flow

### Voice Translation Process

```
┌─────────────────────────────────────┐
│  User Input: Voice Message          │
│  (Audio File: .wav, .mp3, etc.)     │
└────────────┬────────────────────────┘
             │
             ▼
┌─────────────────────────────────────┐
│  Step 1: Speech Recognition         │
│  Voice → Text (Source Language)     │
│  Service: VoiceService              │
└────────────┬────────────────────────┘
             │
             ▼
┌─────────────────────────────────────┐
│  Step 2: Language Translation       │
│  Text: Source → Target Language     │
│  Service: TranslationService        │
└────────────┬────────────────────────┘
             │
             ▼
┌─────────────────────────────────────┐
│  Step 3: Speech Synthesis           │
│  Text → Voice (Target Language)     │
│  Service: TextToSpeechService       │
└────────────┬────────────────────────┘
             │
             ▼
┌─────────────────────────────────────┐
│  Output: Translated Voice Message   │
│  + Source Text + Translated Text    │
└─────────────────────────────────────┘
```

## Configuration

### Environment Variables

See `.env.example` for all available options:

```env
# Flask Server
FLASK_HOST=0.0.0.0          # Server host
FLASK_PORT=5000             # Server port
FLASK_DEBUG=False            # Debug mode

# Google Cloud APIs (optional)
GOOGLE_APPLICATION_CREDENTIALS=path/to/credentials.json

# File Upload
MAX_AUDIO_FILE_SIZE=52428800 # Maximum file size (50MB)
ALLOWED_AUDIO_FORMATS=wav,mp3,flac,ogg
```

## Dependencies

### Core
- **Flask**: Web framework
- **Flask-CORS**: Cross-Origin Resource Sharing

### Speech & Audio
- **SpeechRecognition**: Speech-to-text (with Google Cloud API fallback)
- **google-cloud-speech**: Google Cloud Speech-to-Text API
- **google-cloud-texttospeech**: Google Cloud Text-to-Speech API
- **pydub**: Audio processing
- **librosa**: Audio feature extraction

### Translation
- **google-cloud-translate**: Google Cloud Translation API

### Utilities
- **python-dotenv**: Environment variable management
- **requests**: HTTP library
- **numpy/scipy**: Numerical computing

## Error Handling

The API includes comprehensive error handling:

- **400 Bad Request**: Invalid parameters or missing required fields
- **500 Internal Server Error**: Processing errors with descriptive messages

**Error Response Example:**
```json
{
  "error": "Could not recognize speech"
}
```

## Supported Languages

| Language | Code | Notes |
|----------|------|-------|
| English | `en` | en-US variant |
| Traditional Chinese | `zh` | zh-TW (Taiwan) |

## Testing

### Test Audio Files

Create test audio files in WAV format:

```bash
# Using ffmpeg or other tools
ffmpeg -f lavfi -i "sine=f=1000:d=2" test_audio.wav
```

### Example Test Script

```python
import requests

# Upload and translate
with open('test_audio.wav', 'rb') as f:
    response = requests.post(
        'http://localhost:5000/api/translate',
        files={'audio_file': f},
        data={
            'source_language': 'en',
            'target_language': 'zh'
        }
    )
    print(response.json())
```

## Logging

Logs are printed to console with timestamps and level indicators:

```
INFO:app:Processing translation: en -> zh
INFO:services.voice_service:Speech recognized: Hello world
INFO:services.translation_service:Translating from en to zh-TW
INFO:services.tts_service:Converting text to speech in zh: 你好世界...
```

## Production Deployment

For production deployment:

1. **Use production WSGI server**
   ```bash
   pip install gunicorn
   gunicorn -w 4 -b 0.0.0.0:5000 app:app
   ```

2. **Set up Google Cloud credentials**
   ```bash
   export GOOGLE_APPLICATION_CREDENTIALS=/path/to/credentials.json
   ```

3. **Configure HTTPS/SSL**
   - Use nginx or Apache as reverse proxy
   - Set up SSL certificates

4. **Enable rate limiting and monitoring**
   - Add Flask-Limiter for rate limiting
   - Set up logging and monitoring

## Troubleshooting

### Google Cloud APIs Not Working

1. Check credentials file:
   ```bash
   export GOOGLE_APPLICATION_CREDENTIALS="/path/to/credentials.json"
   ```

2. Verify API is enabled in Google Cloud Console

3. Check internet connection

### Audio File Not Recognized

1. Ensure audio file format is supported (WAV, MP3, FLAC, OGG)
2. Verify audio quality (clear speech, proper sample rate)
3. Check audio file size doesn't exceed MAX_CONTENT_LENGTH

### Translation Not Working

1. Verify both source and target languages are supported ('en', 'zh')
2. Check if Google Cloud Translation API is configured
3. Review logs for API errors

## Contributing

Contributions are welcome! Please:

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

## License

This project is part of the bilingual-voice-translator repository.

## Contact

For questions or issues, please visit: https://github.com/apexcc/bilingual-voice-translator
