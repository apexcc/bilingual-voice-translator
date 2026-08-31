import speech_recognition as sr
import logging
from typing import Tuple

logger = logging.getLogger(__name__)

class VoiceService:
    """
    Service for handling speech recognition
    Converts audio voice messages to text
    """
    
    def __init__(self):
        self.recognizer = sr.Recognizer()
        # Language codes for speech recognition
        self.language_map = {
            'zh': 'zh-CN',  # Traditional Chinese (simplified for API compatibility)
            'en': 'en-US'
        }
    
    def speech_to_text(self, audio_file, language: str = 'en') -> Tuple[str, float]:
        """
        Convert speech (audio file) to text
        
        Args:
            audio_file: Audio file object from Flask request
            language: 'zh' for Chinese or 'en' for English
        
        Returns:
            Tuple of (recognized_text, confidence_score)
        """
        try:
            # Save temporary audio file
            import tempfile
            with tempfile.NamedTemporaryFile(delete=False, suffix='.wav') as tmp_file:
                audio_file.save(tmp_file.name)
                tmp_path = tmp_file.name
            
            # Load audio from file
            with sr.AudioFile(tmp_path) as source:
                audio_data = self.recognizer.record(source)
            
            # Get language code
            lang_code = self.language_map.get(language, 'en-US')
            
            # Recognize speech using Google Speech Recognition
            logger.info(f'Recognizing speech in language: {lang_code}')
            result = self.recognizer.recognize_google(audio_data, language=lang_code)
            
            # Confidence is typically 1.0 for successful recognition
            confidence = 1.0
            
            logger.info(f'Speech recognized: {result}')
            
            # Clean up temporary file
            import os
            os.remove(tmp_path)
            
            return result, confidence
        
        except sr.UnknownValueError:
            logger.warning('Could not understand audio')
            return None, 0.0
        except sr.RequestError as e:
            logger.error(f'API error: {str(e)}')
            return None, 0.0
        except Exception as e:
            logger.error(f'Error in speech recognition: {str(e)}')
            return None, 0.0
