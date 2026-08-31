using BVT.Core.Interfaces;
using BVT.Core.Models;
using Microsoft.Extensions.Logging;

namespace BVT.Translation.Services
{
    /// <summary>
    /// Fallback translation engine for offline translation
    /// </summary>
    public class LocalTranslationEngine : ITranslationEngine
    {
        private readonly ILogger<LocalTranslationEngine> _logger;
        private readonly Dictionary<string, Dictionary<string, string>> _translationCache;

        public LocalTranslationEngine(ILogger<LocalTranslationEngine> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _translationCache = InitializeDictionary();
        }

        public async Task<(string TranslatedText, float ConfidenceScore)> TranslateAsync(
            string text,
            string sourceLanguage,
            string targetLanguage)
        {
            return await Task.Run(() =>
            {
                _logger.LogInformation($"Local translation: {sourceLanguage} -> {targetLanguage}");

                var key = $"{sourceLanguage}_{targetLanguage}";
                if (_translationCache.TryGetValue(key, out var dictionary))
                {
                    if (dictionary.TryGetValue(text.ToLower(), out var translated))
                    {
                        return (translated, 0.9f);
                    }
                }

                // Return original text with lower confidence if not found
                return (text, 0.3f);
            });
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
                var (translatedText, confidence) = await TranslateAsync(
                    request.InputText ?? string.Empty,
                    request.SourceLanguage ?? "auto",
                    request.TargetLanguage);

                result.OriginalText = request.InputText;
                result.TranslatedText = translatedText;
                result.ConfidenceScore = confidence;
                result.Success = true;

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in local translation");
                result.ErrorMessage = ex.Message;
                return result;
            }
        }

        private Dictionary<string, Dictionary<string, string>> InitializeDictionary()
        {
            return new Dictionary<string, Dictionary<string, string>>
            {
                {
                    "zh-tw_en-us", new Dictionary<string, string>
                    {
                        { "你好", "Hello" },
                        { "下午", "Good afternoon" },
                        { "顳上晋", "Good morning" },
                        { "謝謝", "Thank you" },
                        { "是的", "Yes" },
                        { "不是", "No" },
                        { "再見", "Goodbye" }
                    }
                },
                {
                    "en-us_zh-tw", new Dictionary<string, string>
                    {
                        { "hello", "你好" },
                        { "good afternoon", "下午" },
                        { "good morning", "顳上晋" },
                        { "thank you", "謝謝" },
                        { "yes", "是的" },
                        { "no", "不是" },
                        { "goodbye", "再見" }
                    }
                }
            };
        }
    }
}
