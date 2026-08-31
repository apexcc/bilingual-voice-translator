using BVT.Core.Interfaces;
using BVT.Core.Models;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace BVT.Core.Services
{
    /// <summary>
    /// Main orchestrator for bilingual voice translation
    /// </summary>
    public class BilingualTranslator : IBilingualTranslator
    {
        private readonly ILanguageDetector _languageDetector;
        private readonly ITranslationEngine _translationEngine;
        private readonly ILogger<BilingualTranslator> _logger;

        public BilingualTranslator(
            ILanguageDetector languageDetector,
            ITranslationEngine translationEngine,
            ILogger<BilingualTranslator> logger)
        {
            _languageDetector = languageDetector ?? throw new ArgumentNullException(nameof(languageDetector));
            _translationEngine = translationEngine ?? throw new ArgumentNullException(nameof(translationEngine));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<TranslationResult> TranslateVoiceAsync(string audioPath)
        {
            var stopwatch = Stopwatch.StartNew();
            var result = new TranslationResult { Success = false };

            try
            {
                _logger.LogInformation($"Starting voice translation for audio: {audioPath}");

                if (string.IsNullOrWhiteSpace(audioPath))
                {
                    throw new ArgumentException("Audio path cannot be empty", nameof(audioPath));
                }

                // This would integrate with Speech-to-Text service
                // For now, placeholder implementation
                _logger.LogInformation($"Speech-to-Text processing for {audioPath}");

                result.Success = true;
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error translating voice");
                result.ErrorMessage = ex.Message;
                return result;
            }
            finally
            {
                stopwatch.Stop();
                result.ProcessingTimeMs = stopwatch.ElapsedMilliseconds;
            }
        }

        public async Task<TranslationResult> TranslateTextAsync(string text, string targetLanguage)
        {
            var request = new TranslationRequest
            {
                InputText = text,
                TargetLanguage = targetLanguage,
                IncludeAudio = true
            };

            return await ProcessAsync(request);
        }

        public async Task<TranslationResult> ProcessAsync(TranslationRequest request)
        {
            var stopwatch = Stopwatch.StartNew();
            var result = new TranslationResult 
            { 
                RequestId = request.RequestId,
                Success = false 
            };

            try
            {
                _logger.LogInformation($"Processing translation request: {request.RequestId}");

                if (string.IsNullOrWhiteSpace(request.InputText) && string.IsNullOrWhiteSpace(request.AudioPath))
                {
                    throw new ArgumentException("Either InputText or AudioPath must be provided");
                }

                // Step 1: Detect language
                var sourceLanguage = request.SourceLanguage;
                if (string.IsNullOrWhiteSpace(sourceLanguage) && !string.IsNullOrWhiteSpace(request.InputText))
                {
                    sourceLanguage = await _languageDetector.DetectLanguageAsync(request.InputText);
                }

                result.DetectedSourceLanguage = sourceLanguage ?? "unknown";
                result.TargetLanguage = request.TargetLanguage;
                result.OriginalText = request.InputText;

                // Step 2: Translate
                if (!string.IsNullOrWhiteSpace(request.InputText))
                {
                    var (translatedText, confidence) = await _translationEngine.TranslateAsync(
                        request.InputText,
                        sourceLanguage ?? "auto",
                        request.TargetLanguage);

                    result.TranslatedText = translatedText;
                    result.ConfidenceScore = confidence;
                }

                // Step 3: Generate voice output (placeholder)
                if (request.IncludeAudio)
                {
                    _logger.LogInformation($"Generating audio for translated text");
                    // This would integrate with Text-to-Speech service
                }

                result.Success = true;
                _logger.LogInformation($"Translation completed successfully for request: {request.RequestId}");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing translation request");
                result.ErrorMessage = ex.Message;
                return result;
            }
            finally
            {
                stopwatch.Stop();
                result.ProcessingTimeMs = stopwatch.ElapsedMilliseconds;
            }
        }

        public async Task<IEnumerable<LanguageInfo>> GetSupportedLanguagesAsync()
        {
            return await _languageDetector.GetSupportedLanguagesAsync();
        }
    }
}
