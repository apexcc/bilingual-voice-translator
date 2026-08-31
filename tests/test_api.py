import unittest
import json
from io import BytesIO
import sys
import os

# Add parent directory to path
sys.path.insert(0, os.path.abspath(os.path.join(os.path.dirname(__file__), '..')))

from app import app

class APITestCase(unittest.TestCase):
    """Test cases for Flask API endpoints"""
    
    def setUp(self):
        """Set up test client"""
        self.app = app
        self.app.config['TESTING'] = True
        self.client = self.app.test_client()
    
    def test_health_check(self):
        """Test health check endpoint"""
        response = self.client.get('/health')
        self.assertEqual(response.status_code, 200)
        data = json.loads(response.data)
        self.assertEqual(data['status'], 'healthy')
    
    def test_recognize_no_file(self):
        """Test recognize endpoint without audio file"""
        response = self.client.post('/api/recognize')
        self.assertEqual(response.status_code, 400)
        data = json.loads(response.data)
        self.assertIn('error', data)
    
    def test_translate_no_file(self):
        """Test translate endpoint without audio file"""
        response = self.client.post('/api/translate')
        self.assertEqual(response.status_code, 400)
        data = json.loads(response.data)
        self.assertIn('error', data)
    
    def test_synthesize_no_text(self):
        """Test synthesize endpoint without text"""
        response = self.client.post(
            '/api/synthesize',
            data=json.dumps({}),
            content_type='application/json'
        )
        self.assertEqual(response.status_code, 400)
        data = json.loads(response.data)
        self.assertIn('error', data)
    
    def test_invalid_source_language(self):
        """Test with invalid source language"""
        data = {
            'audio_file': (BytesIO(b'fake audio data'), 'test.wav'),
            'source_language': 'invalid'
        }
        response = self.client.post('/api/recognize', data=data)
        self.assertEqual(response.status_code, 400)
    
    def test_invalid_target_language(self):
        """Test with invalid target language"""
        data = {
            'audio_file': (BytesIO(b'fake audio data'), 'test.wav'),
            'source_language': 'en',
            'target_language': 'invalid'
        }
        response = self.client.post('/api/translate', data=data)
        self.assertEqual(response.status_code, 400)

if __name__ == '__main__':
    unittest.main()
