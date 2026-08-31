namespace BVT.Audio.Interfaces
{
    /// <summary>
    /// Interface for audio playback operations
    /// </summary>
    public interface IAudioPlayer
    {
        /// <summary>
        /// Play audio file
        /// </summary>
        /// <param name="audioPath">Path to audio file</param>
        /// <param name="cancellationToken">Cancellation token</param>
        Task PlayAsync(string audioPath, CancellationToken cancellationToken = default);

        /// <summary>
        /// Play audio with volume control
        /// </summary>
        /// <param name="audioPath">Path to audio file</param>
        /// <param name="volume">Volume level (0.0 to 1.0)</param>
        Task PlayAsync(string audioPath, float volume, CancellationToken cancellationToken = default);

        /// <summary>
        /// Stop current playback
        /// </summary>
        Task StopAsync();

        /// <summary>
        /// Check if audio file can be played
        /// </summary>
        Task<bool> CanPlayAsync(string audioPath);
    }
}
