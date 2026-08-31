namespace BVT.Core.Models
{
    /// <summary>
    /// Information about supported languages
    /// </summary>
    public class LanguageInfo
    {
        /// <summary>
        /// Language code (e.g., "zh-TW", "en-US")
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Language name in English
        /// </summary>
        public string EnglishName { get; set; } = string.Empty;

        /// <summary>
        /// Language name in native language
        /// </summary>
        public string NativeName { get; set; } = string.Empty;

        /// <summary>
        /// Whether this language is supported for speech input
        /// </summary>
        public bool SupportsVoiceInput { get; set; }

        /// <summary>
        /// Whether this language is supported for speech output
        /// </summary>
        public bool SupportsVoiceOutput { get; set; }

        /// <summary>
        /// Available voices for this language
        /// </summary>
        public List<VoiceInfo> Voices { get; set; } = new();
    }

    /// <summary>
    /// Information about a specific voice
    /// </summary>
    public class VoiceInfo
    {
        /// <summary>
        /// Voice identifier
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Voice name
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Voice gender (Male, Female, Neutral)
        /// </summary>
        public string Gender { get; set; } = string.Empty;
    }
}
