namespace BVT.Core.Models
{
    /// <summary>
    /// Represents the result of a translation operation
    /// </summary>
    public class TranslationResult
    {
        /// <summary>
        /// Request ID that was processed
        /// </summary>
        public string RequestId { get; set; } = string.Empty;

        /// <summary>
        /// Whether the operation was successful
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Error message if operation failed
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Detected source language
        /// </summary>
        public string DetectedSourceLanguage { get; set; } = string.Empty;

        /// <summary>
        /// Original input text
        /// </summary>
        public string? OriginalText { get; set; }

        /// <summary>
        /// Translated output text
        /// </summary>
        public string? TranslatedText { get; set; }

        /// <summary>
        /// Target language used
        /// </summary>
        public string TargetLanguage { get; set; } = string.Empty;

        /// <summary>
        /// Path to translated audio file (if IncludeAudio was true)
        /// </summary>
        public string? TranslatedAudioPath { get; set; }

        /// <summary>
        /// URL to translated audio (if hosted)
        /// </summary>
        public string? TranslatedAudioUrl { get; set; }

        /// <summary>
        /// Processing time in milliseconds
        /// </summary>
        public long ProcessingTimeMs { get; set; }

        /// <summary>
        /// Timestamp of result
        /// </summary>
        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Confidence score for translation (0-1)
        /// </summary>
        public float ConfidenceScore { get; set; }
    }
}
