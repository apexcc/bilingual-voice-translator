using BVT.Core.Models;

namespace BVT.Core.Interfaces
{
    /// <summary>
    /// Interface for language detection
    /// </summary>
    public interface ILanguageDetector
    {
        /// <summary>
        /// Detect the language of the input text
        /// </summary>
        /// <param name="text">Input text to detect</param>
        /// <returns>Detected language code</returns>
        Task<string> DetectLanguageAsync(string text);

        /// <summary>
        /// Detect language with confidence score
        /// </summary>
        /// <param name="text">Input text to detect</param>
        /// <returns>Language code and confidence score</returns>
        Task<(string LanguageCode, float Confidence)> DetectLanguageWithConfidenceAsync(string text);

        /// <summary>
        /// Get supported languages
        /// </summary>
        Task<IEnumerable<LanguageInfo>> GetSupportedLanguagesAsync();
    }
}
