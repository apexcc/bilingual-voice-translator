namespace BVT.Core.Models
{
    /// <summary>
    /// Metadata about audio files
    /// </summary>
    public class AudioMetadata
    {
        /// <summary>
        /// File path or URI
        /// </summary>
        public string Path { get; set; } = string.Empty;

        /// <summary>
        /// Audio format (WAV, MP3, OGG, etc.)
        /// </summary>
        public string Format { get; set; } = "wav";

        /// <summary>
        /// Sample rate in Hz
        /// </summary>
        public int SampleRate { get; set; } = 16000;

        /// <summary>
        /// Number of channels (1=mono, 2=stereo)
        /// </summary>
        public int Channels { get; set; } = 1;

        /// <summary>
        /// Bit depth (8, 16, 24, 32)
        /// </summary>
        public int BitDepth { get; set; } = 16;

        /// <summary>
        /// Duration in seconds
        /// </summary>
        public double DurationSeconds { get; set; }

        /// <summary>
        /// File size in bytes
        /// </summary>
        public long FileSizeBytes { get; set; }

        /// <summary>
        /// Creation timestamp
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
