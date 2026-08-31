using BVT.Core.Models;

namespace BVT.Core.Interfaces
{
    /// <summary>
    /// Main interface for bilingual voice translation
    /// </summary>
    public interface IBilingualTranslator
    {
        /// <summary>
        /// Translate voice message to text and voice
        /// </summary>
        Task<TranslationResult> TranslateVoiceAsync(string audioPath);

        /// <summary>
        /// Translate text message to voice
        /// </summary>
        Task<TranslationResult> TranslateTextAsync(string text, string targetLanguage);

        /// <summary>
        /// Process translation request with full context
        /// </summary>
        Task<TranslationResult> ProcessAsync(TranslationRequest request);

        /// <summary>
        /// Get supported language pairs
        /// </summary>
        Task<IEnumerable<LanguageInfo>> GetSupportedLanguagesAsync();
    }
}
