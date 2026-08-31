using BVT.Core.Models;

namespace BVT.Core.Interfaces
{
    /// <summary>
    /// Interface for translation engine
    /// </summary>
    public interface ITranslationEngine
    {
        /// <summary>
        /// Translate text from source to target language
        /// </summary>
        Task<(string TranslatedText, float ConfidenceScore)> TranslateAsync(
            string text,
            string sourceLanguage,
            string targetLanguage);

        /// <summary>
        /// Translate with full context
        /// </summary>
        Task<TranslationResult> TranslateWithContextAsync(TranslationRequest request);
    }
}
