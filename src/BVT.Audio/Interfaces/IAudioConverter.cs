namespace BVT.Audio.Interfaces
{
    /// <summary>
    /// Interface for audio format conversion
    /// </summary>
    public interface IAudioConverter
    {
        /// <summary>
        /// Convert audio file to different format
        /// </summary>
        /// <param name="inputPath">Input audio file path</param>
        /// <param name="outputPath">Output audio file path</param>
        /// <param name="format">Target format (wav, mp3, ogg)</param>
        Task<bool> ConvertAsync(string inputPath, string outputPath, string format);

        /// <summary>
        /// Normalize audio file
        /// </summary>
        Task<bool> NormalizeAsync(string inputPath, string outputPath);

        /// <summary>
        /// Get supported formats
        /// </summary>
        Task<IEnumerable<string>> GetSupportedFormatsAsync();
    }
}
