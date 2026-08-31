namespace BVT.Audio.Interfaces
{
    /// <summary>
    /// Interface for audio recording operations
    /// </summary>
    public interface IAudioRecorder
    {
        /// <summary>
        /// Start recording audio from microphone
        /// </summary>
        /// <param name="durationSeconds">Duration to record in seconds</param>
        /// <param name="cancellationToken">Cancellation token</param>
        Task<string> RecordAsync(int durationSeconds, CancellationToken cancellationToken = default);

        /// <summary>
        /// Record audio with custom parameters
        /// </summary>
        Task<string> RecordAsync(AudioRecordingOptions options, CancellationToken cancellationToken = default);

        /// <summary>
        /// Check if microphone is available
        /// </summary>
        Task<bool> IsMicrophoneAvailableAsync();
    }

    /// <summary>
    /// Options for audio recording
    /// </summary>
    public class AudioRecordingOptions
    {
        /// <summary>
        /// Duration in seconds
        /// </summary>
        public int DurationSeconds { get; set; } = 10;

        /// <summary>
        /// Output file path
        /// </summary>
        public string OutputPath { get; set; } = Path.Combine(Path.GetTempPath(), $"recording_{Guid.NewGuid()}.wav");

        /// <summary>
        /// Sample rate in Hz (16000, 44100, 48000)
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
    }
}
