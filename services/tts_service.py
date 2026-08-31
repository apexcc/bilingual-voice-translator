import logging
import base64
import io
from typing import Optional

logger = logging.getLogger(__name__)

class TextToSpeechService:
    """
    Service for handling text-to-speech synthesis
    Converts text to audio voice messages
    """
    
    def __init__(self):
        # Initialize text-to-speech client
        try:
            from google.cloud import texttospeech
            self.tts_client = texttospeech.TextToSpeechClient()
            self.use_google_api = True
            logger.info('Google Cloud Text-to-Speech API initialized')
        except Exception as e:
            logger.warning(f'Google Cloud API not available: {str(e)}. Using fallback TTS.')
            self.use_google_api = False
            self.tts_client = None
        
        # Voice configurations
        self.voice_map = {
            'zh': {
                'language_code': 'zh-TW',
                'name': 'zh-TW-Wavenet-A',
                'ssml_gender': 'FEMALE'
            },
            'en': {
                'language_code': 'en-US',
                'name': 'en-US-Neural2-A',
                'ssml_gender': 'FEMALE'
            }
        }
    
    def text_to_speech(self, text: str, language: str = 'en') -> Optional[str]:
        """
        Convert text to speech audio and return as base64 encoded string
        
        Args:
            text: Text to convert to speech
            language: 'zh' for Traditional Chinese or 'en' for English
        
        Returns:
            Base64 encoded audio string or None if synthesis fails
        """
        try:
            if not text or len(text.strip()) == 0:
                logger.warning('Empty text provided for TTS')
                return None
            
            logger.info(f'Converting text to speech in {language}: {text[:50]}...')
            
            if self.use_google_api and self.tts_client:
                # Use Google Cloud Text-to-Speech API
                audio_data = self._google_tts(text, language)
            else:
                # Fallback: use pyttsx3 or another offline TTS
                logger.warning('Using fallback TTS method')
                audio_data = self._fallback_tts(text, language)
            
            if audio_data:
                # Convert to base64
                audio_base64 = base64.b64encode(audio_data).decode('utf-8')
                logger.info('Text-to-speech conversion complete')
                return audio_base64
            else:
                logger.error('Failed to generate audio')
                return None
        
        except Exception as e:
            logger.error(f'TTS error: {str(e)}')
            return None
    
    def _google_tts(self, text: str, language: str) -> Optional[bytes]:
        """
        Use Google Cloud Text-to-Speech API
        
        Args:
            text: Text to convert
            language: Language code
        
        Returns:
            Audio bytes or None
        """
        try:
            from google.cloud import texttospeech
            
            # Get voice configuration
            voice_config = self.voice_map.get(language, self.voice_map['en'])
            
            # Set synthesis input
            synthesis_input = texttospeech.SynthesisInput(text=text)
            
            # Build voice
            voice = texttospeech.VoiceSelectionParams(
                language_code=voice_config['language_code'],
                name=voice_config['name'],
                ssml_gender=texttospeech.SsmlVoiceGender.FEMALE
            )
            
            # Select audio encoding
            audio_config = texttospeech.AudioConfig(
                audio_encoding=texttospeech.AudioEncoding.MP3
            )
            
            # Perform text-to-speech request
            response = self.tts_client.synthesize_speech(
                input=synthesis_input,
                voice=voice,
                audio_config=audio_config
            )
            
            return response.audio_content
        
        except Exception as e:
            logger.error(f'Google TTS error: {str(e)}')
            return None
    
    def _fallback_tts(self, text: str, language: str) -> Optional[bytes]:
        """
        Fallback TTS using pyttsx3 (offline, requires installation)
        
        Args:
            text: Text to convert
            language: Language code
        
        Returns:
            Audio bytes or None
        """
        try:
            import pyttsx3
            
            # Create engine
            engine = pyttsx3.init()
            
            # Set language-specific properties
            if language == 'zh':
                engine.setProperty('voice', 'Mandarin')  # Adjust based on available voices
            else:
                engine.setProperty('voice', 'english')
            
            # Set speech rate
            engine.setProperty('rate', 150)
            
            # Save to bytes buffer
            audio_buffer = io.BytesIO()
            engine.save_to_file(text, 'temp_audio.mp3')
            engine.runAndWait()
            
            # Read the saved file
            with open('temp_audio.mp3', 'rb') as f:
                audio_data = f.read()
            
            # Clean up
            import os
            os.remove('temp_audio.mp3')
            
            return audio_data
        
        except Exception as e:
            logger.error(f'Fallback TTS error: {str(e)}')
            logger.info('pyttsx3 may need to be installed: pip install pyttsx3')
            return None
