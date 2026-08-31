import logging
from typing import Optional

logger = logging.getLogger(__name__)

class TranslationService:
    """
    Service for handling language translation
    Supports Traditional Chinese and English
    """
    
    def __init__(self):
        # Initialize translation client
        # Using Google Cloud Translation API
        try:
            from google.cloud import translate_v2
            self.translator = translate_v2.Client()
            self.use_google_api = True
            logger.info('Google Cloud Translation API initialized')
        except Exception as e:
            logger.warning(f'Google Cloud API not available: {str(e)}. Using fallback translation.')
            self.use_google_api = False
            self.translator = None
        
        # Language code mappings
        self.language_map = {
            'zh': 'zh-TW',  # Traditional Chinese
            'en': 'en'
        }
    
    def translate(self, text: str, source_language: str = 'en', target_language: str = 'zh') -> Optional[str]:
        """
        Translate text from source language to target language
        
        Args:
            text: Text to translate
            source_language: 'zh' for Chinese or 'en' for English
            target_language: 'zh' for Chinese or 'en' for English
        
        Returns:
            Translated text or None if translation fails
        """
        try:
            if source_language == target_language:
                logger.info('Source and target languages are the same, returning original text')
                return text
            
            source_lang_code = self.language_map.get(source_language, source_language)
            target_lang_code = self.language_map.get(target_language, target_language)
            
            logger.info(f'Translating from {source_lang_code} to {target_lang_code}')
            
            if self.use_google_api and self.translator:
                # Use Google Cloud Translation API
                result = self.translator.translate_text(
                    text,
                    source_language_code=source_lang_code,
                    target_language_code=target_lang_code
                )
                translated_text = result['translatedText']
            else:
                # Fallback: use simple rule-based or mock translation
                logger.warning('Using fallback translation method')
                translated_text = self._fallback_translate(text, source_language, target_language)
            
            logger.info(f'Translation complete: {translated_text}')
            return translated_text
        
        except Exception as e:
            logger.error(f'Translation error: {str(e)}')
            return None
    
    def _fallback_translate(self, text: str, source_language: str, target_language: str) -> str:
        """
        Fallback translation method (rule-based dictionary lookup)
        In production, consider using a library like 'translators' or 'textblob'
        
        Args:
            text: Text to translate
            source_language: Source language code
            target_language: Target language code
        
        Returns:
            Translated text (mock translation for demo)
        """
        # Basic dictionary for demonstration
        dictionary = {
            'hello': '你好',
            'good morning': '早上好',
            'thank you': '謝謝',
            'goodbye': '再見',
            'yes': '是',
            'no': '不是',
            'how are you': '你好嗎',
            'nice to meet you': '很高興認識你',
            '你好': 'hello',
            '早上好': 'good morning',
            '謝謝': 'thank you',
            '再見': 'goodbye',
            '是': 'yes',
            '不是': 'no',
            '你好嗎': 'how are you',
            '很高興認識你': 'nice to meet you'
        }
        
        text_lower = text.lower()
        
        # Try exact match
        if text_lower in dictionary:
            return dictionary[text_lower]
        
        # Try word-by-word translation
        words = text_lower.split()
        translated_words = [dictionary.get(word, word) for word in words]
        
        return ' '.join(translated_words)
