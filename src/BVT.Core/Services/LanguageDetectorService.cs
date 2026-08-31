using BVT.Core.Interfaces;
using BVT.Core.Models;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;

namespace BVT.Core.Services
{
    /// <summary>
    /// Default language detector implementation
    /// </summary>
    public class LanguageDetectorService : ILanguageDetector
    {
        private readonly ILogger<LanguageDetectorService> _logger;

        public LanguageDetectorService(ILogger<LanguageDetectorService> logger)
        {
            _logger = logger;
        }

        public async Task<string> DetectLanguageAsync(string text)
        {
            var (languageCode, _) = await DetectLanguageWithConfidenceAsync(text);
            return languageCode;
        }

        public async Task<(string LanguageCode, float Confidence)> DetectLanguageWithConfidenceAsync(string text)
        {
            return await Task.Run(() =>
            {
                if (string.IsNullOrWhiteSpace(text))
                    return ("unknown", 0f);

                // Check for Chinese characters (Traditional or Simplified)
                if (ContainsChineseCharacters(text))
                {
                    var confidence = CalculateChineseConfidence(text);
                    _logger.LogInformation($"Detected Traditional Chinese with confidence: {confidence}");
                    return ("zh-TW", confidence);
                }

                // Default to English
                var engConfidence = CalculateEnglishConfidence(text);
                _logger.LogInformation($"Detected English with confidence: {engConfidence}");
                return ("en-US", engConfidence);
            });
        }

        public async Task<IEnumerable<LanguageInfo>> GetSupportedLanguagesAsync()
        {
            return await Task.FromResult(new List<LanguageInfo>
            {
                new LanguageInfo
                {
                    Code = "zh-TW",
                    EnglishName = "Traditional Chinese",
                    NativeName = "繁體中文",
                    SupportsVoiceInput = true,
                    SupportsVoiceOutput = true,
                    Voices = new List<VoiceInfo>
                    {
                        new VoiceInfo { Id = "zh-TW-HsiaoYuNeural", Name = "Hsiao Yu", Gender = "Female" },
                        new VoiceInfo { Id = "zh-TW-YunJheNeural", Name = "Yun Jhe", Gender = "Male" }
                    }
                },
                new LanguageInfo
                {
                    Code = "en-US",
                    EnglishName = "English",
                    NativeName = "English",
                    SupportsVoiceInput = true,
                    SupportsVoiceOutput = true,
                    Voices = new List<VoiceInfo>
                    {
                        new VoiceInfo { Id = "en-US-AriaNeural", Name = "Aria", Gender = "Female" },
                        new VoiceInfo { Id = "en-US-GuyNeural", Name = "Guy", Gender = "Male" }
                    }
                }
            });
        }

        private bool ContainsChineseCharacters(string text)
        {
            // Unicode ranges for Chinese characters
            var chinesePattern = @"[\u4e00-\u9fff\u3400-\u4dbf]";
            return Regex.IsMatch(text, chinesePattern);
        }

        private float CalculateChineseConfidence(string text)
        {
            var chinesePattern = @"[\u4e00-\u9fff\u3400-\u4dbf]";
            var chineseCount = Regex.Matches(text, chinesePattern).Count;
            return Math.Min(1.0f, (float)chineseCount / text.Length);
        }

        private float CalculateEnglishConfidence(string text)
        {
            var englishPattern = @"[a-zA-Z]";
            var englishCount = Regex.Matches(text, englishPattern).Count;
            return Math.Min(1.0f, (float)englishCount / text.Length);
        }
    }
}
