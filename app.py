from flask import Flask, request, jsonify
from flask_cors import CORS
import os
from dotenv import load_dotenv
from services.voice_service import VoiceService
from services.translation_service import TranslationService
from services.tts_service import TextToSpeechService
import logging

load_dotenv()

app = Flask(__name__)
CORS(app)

# Configure logging
logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)

# Initialize services
voice_service = VoiceService()
translation_service = TranslationService()
tts_service = TextToSpeechService()

@app.route('/health', methods=['GET'])
def health_check():
    """Health check endpoint"""
    return jsonify({'status': 'healthy', 'service': 'Bilingual Voice Translator'}), 200

@app.route('/api/translate', methods=['POST'])
def translate_voice():
    """
    Main endpoint for voice translation
    
    Expected POST data:
    - audio_file: Audio file (WAV, MP3, etc.)
    - source_language: 'zh' for Traditional Chinese, 'en' for English
    - target_language: 'zh' for Traditional Chinese, 'en' for English
    
    Returns:
    - translated_text: Translated text
    - translated_audio: Base64 encoded audio file
    - source_text: Recognized source text
    - confidence: Speech recognition confidence score
    """
    try:
        # Validate request
        if 'audio_file' not in request.files:
            return jsonify({'error': 'No audio file provided'}), 400
        
        audio_file = request.files['audio_file']
        source_language = request.form.get('source_language', 'en')
        target_language = request.form.get('target_language', 'zh')
        
        if source_language not in ['zh', 'en']:
            return jsonify({'error': 'Invalid source language. Use "zh" or "en"'}), 400
        if target_language not in ['zh', 'en']:
            return jsonify({'error': 'Invalid target language. Use "zh" or "en"'}), 400
        
        logger.info(f'Processing translation: {source_language} -> {target_language}')
        
        # Step 1: Speech to Text (Voice Recognition)
        logger.info('Step 1: Recognizing speech...')
        recognized_text, confidence = voice_service.speech_to_text(
            audio_file,
            language=source_language
        )
        
        if not recognized_text:
            return jsonify({'error': 'Could not recognize speech'}), 400
        
        logger.info(f'Recognized text: {recognized_text}')
        
        # Step 2: Language Translation
        logger.info('Step 2: Translating text...')
        translated_text = translation_service.translate(
            recognized_text,
            source_language=source_language,
            target_language=target_language
        )
        
        logger.info(f'Translated text: {translated_text}')
        
        # Step 3: Text to Speech (Voice Synthesis)
        logger.info('Step 3: Generating speech from translated text...')
        audio_base64 = tts_service.text_to_speech(
            translated_text,
            language=target_language
        )
        
        logger.info('Translation complete')
        
        return jsonify({
            'success': True,
            'source_text': recognized_text,
            'source_language': source_language,
            'translated_text': translated_text,
            'target_language': target_language,
            'translated_audio': audio_base64,
            'confidence': confidence
        }), 200
    
    except Exception as e:
        logger.error(f'Error in translation: {str(e)}')
        return jsonify({'error': f'Translation failed: {str(e)}'}), 500

@app.route('/api/recognize', methods=['POST'])
def recognize_speech():
    """
    Endpoint for speech recognition only
    
    Expected POST data:
    - audio_file: Audio file (WAV, MP3, etc.)
    - language: 'zh' for Traditional Chinese, 'en' for English
    
    Returns:
    - recognized_text: Recognized text
    - confidence: Recognition confidence score
    """
    try:
        if 'audio_file' not in request.files:
            return jsonify({'error': 'No audio file provided'}), 400
        
        audio_file = request.files['audio_file']
        language = request.form.get('language', 'en')
        
        if language not in ['zh', 'en']:
            return jsonify({'error': 'Invalid language. Use "zh" or "en"'}), 400
        
        recognized_text, confidence = voice_service.speech_to_text(audio_file, language)
        
        return jsonify({
            'success': True,
            'recognized_text': recognized_text,
            'language': language,
            'confidence': confidence
        }), 200
    
    except Exception as e:
        logger.error(f'Error in speech recognition: {str(e)}')
        return jsonify({'error': f'Recognition failed: {str(e)}'}), 500

@app.route('/api/synthesize', methods=['POST'])
def synthesize_speech():
    """
    Endpoint for text to speech synthesis only
    
    Expected POST data:
    - text: Text to convert to speech
    - language: 'zh' for Traditional Chinese, 'en' for English
    
    Returns:
    - audio: Base64 encoded audio file
    """
    try:
        data = request.get_json()
        
        if not data or 'text' not in data:
            return jsonify({'error': 'No text provided'}), 400
        
        text = data['text']
        language = data.get('language', 'en')
        
        if language not in ['zh', 'en']:
            return jsonify({'error': 'Invalid language. Use "zh" or "en"'}), 400
        
        audio_base64 = tts_service.text_to_speech(text, language)
        
        return jsonify({
            'success': True,
            'audio': audio_base64,
            'language': language
        }), 200
    
    except Exception as e:
        logger.error(f'Error in speech synthesis: {str(e)}')
        return jsonify({'error': f'Synthesis failed: {str(e)}'}), 500

if __name__ == '__main__':
    app.run(
        host=os.getenv('FLASK_HOST', '0.0.0.0'),
        port=int(os.getenv('FLASK_PORT', 5000)),
        debug=os.getenv('FLASK_DEBUG', False)
    )
