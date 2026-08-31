using BVT.Core.Interfaces;
using BVT.Core.Models;
using Microsoft.Extensions.Logging;

namespace BVT.Translation.Services
{
    /// <summary>
    /// Translation engine implementation using Google Cloud Translation API
    /// </summary>
    public class GoogleTranslationEngine : ITranslationEngine
    {
        private readonly ILogger<GoogleTranslationEngine> _logger;
        private readonly string _projectId;
        private readonly ILanguageDetector _languageDetector;
        private readonly Dictionary<string, string> _languageCodeMap;

        public GoogleTranslationEngine(
            string projectId,
            ILanguageDetector languageDetector,
            ILogger<GoogleTranslationEngine> logger)
        {
            _projectId = projectId ?? throw new ArgumentNullException(nameof(projectId));
            _languageDetector = languageDetector ?? throw new ArgumentNullException(nameof(languageDetector));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            // Initialize language code mapping
            _languageCodeMap = new Dictionary<string, string>
            {
                { "zh-TW", "zh-TW" },  // Traditional Chinese
                { "zh-CN", "zh-CN" },  // Simplified Chinese
                { "en-US", "en" },     // English
                { "en", "en" },        // English (short form)
                { "zh", "zh-CN" }      // Chinese (default to Simplified)
            };
        }

        public async Task<(string TranslatedText, float ConfidenceScore)> TranslateAsync(
            string text,
            string sourceLanguage,
            string targetLanguage)
        {
            try
            {
                _logger.LogInformation(
                    $"Translating text from {sourceLanguage} to {targetLanguage}: {text.Substring(0, Math.Min(50, text.Length))}");

                // Normalize language codes
                var sourceLang = NormalizeLanguageCode(sourceLanguage);
                var targetLang = NormalizeLanguageCode(targetLanguage);

                // For demonstration, return simulated translation
                // In production, this would call Google Cloud Translation API
                var translatedText = await SimulateTranslationAsync(text, sourceLang, targetLang);
                var confidence = 0.95f; // Simulated confidence

                _logger.LogInformation($"Translation successful. Confidence: {confidence}");
                return (translatedText, confidence);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during translation");
                throw;
            }
        }

        public async Task<TranslationResult> TranslateWithContextAsync(TranslationRequest request)
        {
            var result = new TranslationResult
            {
                RequestId = request.RequestId,
                Success = false
            };

            try
            {
                if (string.IsNullOrWhiteSpace(request.InputText))
                {
                    throw new ArgumentException("Input text is required");
                }

                var sourceLanguage = request.SourceLanguage ?? "auto";
                if (sourceLanguage == "auto")
                {
                    sourceLanguage = await _languageDetector.DetectLanguageAsync(request.InputText);
                }

                var (translatedText, confidence) = await TranslateAsync(
                    request.InputText,
                    sourceLanguage,
                    request.TargetLanguage);

                result.OriginalText = request.InputText;
                result.TranslatedText = translatedText;
                result.ConfidenceScore = confidence;
                result.DetectedSourceLanguage = sourceLanguage;
                result.TargetLanguage = request.TargetLanguage;
                result.Success = true;

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in TranslateWithContextAsync");
                result.ErrorMessage = ex.Message;
                return result;
            }
        }

        private string NormalizeLanguageCode(string languageCode)
        {
            if (string.IsNullOrWhiteSpace(languageCode))
                return "zh-TW"; // Default to Traditional Chinese

            return _languageCodeMap.TryGetValue(languageCode, out var mapped) ? mapped : languageCode;
        }

        private async Task<string> SimulateTranslationAsync(string text, string sourceLanguage, string targetLanguage)
        {
            // Simulated translation for demonstration
            return await Task.FromResult(SimulateTranslation(text, sourceLanguage, targetLanguage));
        }

        private string SimulateTranslation(string text, string sourceLanguage, string targetLanguage)
        {
            var isChinese = sourceLanguage.StartsWith("zh");
            var targetIsChinese = targetLanguage.StartsWith("zh");

            // Simple demo translations
            if (isChinese && !targetIsChinese)
            {
                return DemoChinese2English(text);
            }
            else if (!isChinese && targetIsChinese)
            {
                return DemoEnglish2Chinese(text);
            }
            else
            {
                return text; // Return original if same language
            }
        }

        private string DemoChinese2English(string text)
        {
            var translations = new Dictionary<string, string>
            {
                { "你好", "Hello" },
                { "下午", "Good afternoon" },
                { "顳上晋", "Good morning" },
                { "謝謝", "Thank you" },
                { "是的", "Yes" },
                { "不是", "No" },
                { "我是一个開發者", "I am a developer" },
                { "這是個好主意", "This is a good idea" }
            };

            foreach (var kvp in translations)
            {
                if (text.Contains(kvp.Key))
                    return text.Replace(kvp.Key, kvp.Value);
            }

            return $"[Translated from Chinese] {text}";
        }

        private string DemoEnglish2Chinese(string text)
        {
            var translations = new Dictionary<string, string>
            {
                { "hello", "你好" },
                { "good afternoon", "下午" },
                { "good morning", "顳上晋" },
                { "thank you", "謝謝" },
                { "yes", "是的" },
                { "no", "不是" },
                { "developer", "開發者" },
                { "good idea", "好主意" }
            };

            var lowerText = text.ToLower();
            foreach (var kvp in translations)
            {
                if (lowerText.Contains(kvp.Key))
                    return text.Replace(kvp.Key, kvp.Value, StringComparison.OrdinalIgnoreCase);
            }

            return $"[繁體中文版本] {text}";
        }
    }
}
