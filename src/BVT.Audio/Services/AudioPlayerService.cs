using BVT.Audio.Interfaces;
using Microsoft.Extensions.Logging;
using NAudio.Wave;

namespace BVT.Audio.Services
{
    /// <summary>
    /// Audio player implementation using NAudio
    /// </summary>
    public class AudioPlayerService : IAudioPlayer
    {
        private readonly ILogger<AudioPlayerService> _logger;
        private IWavePlayer? _wavePlayer;

        public AudioPlayerService(ILogger<AudioPlayerService> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task PlayAsync(string audioPath, CancellationToken cancellationToken = default)
        {
            await PlayAsync(audioPath, 1.0f, cancellationToken);
        }

        public async Task PlayAsync(string audioPath, float volume, CancellationToken cancellationToken = default)
        {
            return await Task.Run(() =>
            {
                try
                {
                    if (!File.Exists(audioPath))
                    {
                        throw new FileNotFoundException($"Audio file not found: {audioPath}");
                    }

                    _logger.LogInformation($"Starting audio playback: {audioPath}");

                    _wavePlayer = new WaveOutEvent();
                    var audioReader = new AudioFileReader(audioPath)
                    {
                        Volume = Math.Max(0.0f, Math.Min(1.0f, volume))
                    };

                    _wavePlayer.Init(audioReader);
                    _wavePlayer.Play();

                    // Wait for playback to complete
                    while (_wavePlayer.PlaybackState == PlaybackState.Playing)
                    {
                        System.Threading.Thread.Sleep(100);
                    }

                    _logger.LogInformation($"Audio playback completed: {audioPath}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during audio playback");
                    throw;
                }
                finally
                {
                    _wavePlayer?.Dispose();
                }
            }, cancellationToken);
        }

        public async Task StopAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    if (_wavePlayer?.PlaybackState == PlaybackState.Playing)
                    {
                        _wavePlayer.Stop();
                        _logger.LogInformation("Audio playback stopped");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error stopping audio playback");
                }
            });
        }

        public async Task<bool> CanPlayAsync(string audioPath)
        {
            return await Task.Run(() =>
            {
                try
                {
                    if (!File.Exists(audioPath))
                    {
                        return false;
                    }

                    var extension = Path.GetExtension(audioPath).ToLower();
                    var supportedFormats = new[] { ".wav", ".mp3", ".flac" };
                    return supportedFormats.Contains(extension);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error checking if audio can be played");
                    return false;
                }
            });
        }
    }
}
