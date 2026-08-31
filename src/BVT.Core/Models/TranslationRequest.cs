namespace BVT.Core.Models
{
    /// <summary>
    /// Represents a translation request for voice or text input
    /// </summary>
    public class TranslationRequest
    {
        /// <summary>
        /// Unique identifier for the request
        /// </summary>
        public string RequestId { get; set; } = Guid.NewGuid().ToString();

        /// <summary>
        /// Input text to translate
        /// </summary>
        public string? InputText { get; set; }

        /// <summary>
        /// Path to input audio file
        /// </summary>
        public string? AudioPath { get; set; }

        /// <summary>
        /// Source language code (auto-detected if not provided)
        /// </summary>
        public string? SourceLanguage { get; set; }

        /// <summary>
        /// Target language code
        /// </summary>
        public string TargetLanguage { get; set; } = "en-US";

        /// <summary>
        /// Whether to include audio output in response
        /// </summary>
        public bool IncludeAudio { get; set; } = true;

        /// <summary>
        /// Voice preference for TTS output
        /// </summary>
        public string? PreferredVoice { get; set; }

        /// <summary>
        /// Speech rate for TTS (0.5 to 2.0)
        /// </summary>
        public float SpeechRate { get; set; } = 1.0f;

        /// <summary>
        /// Request timestamp
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
