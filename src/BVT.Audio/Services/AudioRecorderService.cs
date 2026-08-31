using BVT.Audio.Interfaces;
using Microsoft.Extensions.Logging;
using NAudio.Wave;

namespace BVT.Audio.Services
{
    /// <summary>
    /// Audio recorder implementation using NAudio
    /// </summary>
    public class AudioRecorderService : IAudioRecorder
    {
        private readonly ILogger<AudioRecorderService> _logger;
        private IWaveIn? _waveInDevice;
        private WaveFileWriter? _writer;

        public AudioRecorderService(ILogger<AudioRecorderService> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<string> RecordAsync(int durationSeconds, CancellationToken cancellationToken = default)
        {
            var options = new AudioRecordingOptions { DurationSeconds = durationSeconds };
            return await RecordAsync(options, cancellationToken);
        }

        public async Task<string> RecordAsync(AudioRecordingOptions options, CancellationToken cancellationToken = default)
        {
            return await Task.Run(() =>
            {
                try
                {
                    _logger.LogInformation($"Starting audio recording for {options.DurationSeconds} seconds");

                    // Ensure output directory exists
                    var directory = Path.GetDirectoryName(options.OutputPath);
                    if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }

                    _waveInDevice = new WaveInEvent
                    {
                        DeviceNumber = 0,
                        WaveFormat = new WaveFormat(options.SampleRate, options.BitDepth, options.Channels)
                    };

                    _writer = new WaveFileWriter(options.OutputPath, _waveInDevice.WaveFormat);

                    _waveInDevice.DataAvailable += (s, e) =>
                    {
                        _writer?.Write(e.Buffer, 0, e.BytesRecorded);
                    };

                    _waveInDevice.StartRecording();

                    // Wait for specified duration
                    System.Threading.Thread.Sleep(options.DurationSeconds * 1000);

                    _waveInDevice.StopRecording();

                    _logger.LogInformation($"Recording completed. File saved to: {options.OutputPath}");
                    return options.OutputPath;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during audio recording");
                    throw;
                }
                finally
                {
                    _writer?.Dispose();
                    _waveInDevice?.Dispose();
                }
            }, cancellationToken);
        }

        public async Task<bool> IsMicrophoneAvailableAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    var deviceCount = WaveInEvent.DeviceCount;
                    var available = deviceCount > 0;
                    _logger.LogInformation($"Microphone available: {available} (Device count: {deviceCount})");
                    return available;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error checking microphone availability");
                    return false;
                }
            });
        }
    }
}
