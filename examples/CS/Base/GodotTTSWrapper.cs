using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace TTSApi.Godot
{
    public partial class GodotTTSWrapper : Node
    {
        [Export] public string ServerUrl { get; set; } = "http://localhost:5000";
        [Export] public AudioStreamPlayer AudioPlayer { get; set; }

        private TTSApiClient _apiClient;
        private HttpRequest _httpRequest;

        [Signal] public delegate void HealthReceivedEventHandler(HealthResponse response);
        [Signal] public delegate void EnginesReceivedEventHandler(EnginesResponse response);
        [Signal] public delegate void CharactersReceivedEventHandler(CharactersResponse response);
        [Signal] public delegate void CharacterDataReceivedEventHandler(CharacterData data);
        [Signal] public delegate void CharacterImageReceivedEventHandler(ImageTexture texture);
        [Signal] public delegate void AudioSynthesizedEventHandler(AudioStream audioStream);
        [Signal] public delegate void SynthesizeUrlReceivedEventHandler(SynthesizeUrlResponse response);
        [Signal] public delegate void CharacterUploadedEventHandler(UploadCharacterResponse response);
        [Signal] public delegate void ErrorOccurredEventHandler(string error);

        public override void _Ready()
        {
            _apiClient = new TTSApiClient(ServerUrl);

            _httpRequest = new HttpRequest();
            AddChild(_httpRequest);
            _httpRequest.RequestCompleted += OnHttpRequestCompleted;

            if (AudioPlayer == null)
            {
                AudioPlayer = GetNode<AudioStreamPlayer>("AudioStreamPlayer");
                if (AudioPlayer == null)
                {
                    AudioPlayer = new AudioStreamPlayer();
                    AddChild(AudioPlayer);
                }
            }
        }

        public override void _ExitTree()
        {
            _apiClient?.Dispose();
        }

        public async void GetHealthAsync()
        {
            try
            {
                var response = await _apiClient.GetHealthAsync();
                EmitSignal(SignalName.HealthReceived, response);
            }
            catch (Exception e)
            {
                EmitSignal(SignalName.ErrorOccurred, $"Health check failed: {e.Message}");
            }
        }

        public async void GetEnginesAsync()
        {
            try
            {
                var response = await _apiClient.GetEnginesAsync();
                EmitSignal(SignalName.EnginesReceived, response);
            }
            catch (Exception e)
            {
                EmitSignal(SignalName.ErrorOccurred, $"Get engines failed: {e.Message}");
            }
        }

        public async void GetCharactersAsync()
        {
            try
            {
                var response = await _apiClient.GetCharactersAsync();
                EmitSignal(SignalName.CharactersReceived, response);
            }
            catch (Exception e)
            {
                EmitSignal(SignalName.ErrorOccurred, $"Get characters failed: {e.Message}");
            }
        }

        public async void GetCharacterDataAsync(string characterName)
        {
            try
            {
                var response = await _apiClient.GetCharacterDataAsync(characterName);
                EmitSignal(SignalName.CharacterDataReceived, response);
            }
            catch (Exception e)
            {
                EmitSignal(SignalName.ErrorOccurred, $"Get character data failed: {e.Message}");
            }
        }

        public async void GetCharacterImageAsync(string characterName)
        {
            try
            {
                var imageData = await _apiClient.GetCharacterImageAsync(characterName);
                var image = new Image();
                var error = image.LoadPngFromBuffer(imageData);
                if (error == Error.Ok)
                {
                    var texture = ImageTexture.CreateFromImage(image);
                    EmitSignal(SignalName.CharacterImageReceived, texture);
                }
                else
                {
                    error = image.LoadJpgFromBuffer(imageData);
                    if (error == Error.Ok)
                    {
                        var texture = ImageTexture.CreateFromImage(image);
                        EmitSignal(SignalName.CharacterImageReceived, texture);
                    }
                    else
                    {
                        EmitSignal(SignalName.ErrorOccurred, "Failed to load character image");
                    }
                }
            }
            catch (Exception e)
            {
                EmitSignal(SignalName.ErrorOccurred, $"Get character image failed: {e.Message}");
            }
        }

        public async void SynthesizeAndPlayAsync(string text, string engine = null, string character = null, int steps = 10, bool cleanText = true)
        {
            try
            {
                var request = new SynthesizeRequest
                {
                    Text = text,
                    Engine = engine,
                    Character = character,
                    Steps = steps,
                    CleanText = cleanText
                };

                var audioData = await _apiClient.SynthesizeToAudioAsync(request);
                var audioStream = LoadAudioStreamFromData(audioData);

                if (audioStream != null)
                {
                    EmitSignal(SignalName.AudioSynthesized, audioStream);
                    if (AudioPlayer != null)
                    {
                        AudioPlayer.Stream = audioStream;
                        AudioPlayer.Play();
                    }
                }
                else
                {
                    EmitSignal(SignalName.ErrorOccurred, "Failed to create audio stream from synthesized data");
                }
            }
            catch (Exception e)
            {
                EmitSignal(SignalName.ErrorOccurred, $"Synthesize and play failed: {e.Message}");
            }
        }

        public async void SynthesizeToUrlAsync(string text, string engine = null, string character = null, int steps = 10, bool cleanText = true)
        {
            try
            {
                var request = new SynthesizeRequest
                {
                    Text = text,
                    Engine = engine,
                    Character = character,
                    Steps = steps,
                    CleanText = cleanText
                };

                var response = await _apiClient.SynthesizeToUrlAsync(request);
                EmitSignal(SignalName.SynthesizeUrlReceived, response);
            }
            catch (Exception e)
            {
                EmitSignal(SignalName.ErrorOccurred, $"Synthesize to URL failed: {e.Message}");
            }
        }

        public async void SynthesizeToFileAsync(string text, string outputPath, string engine = null, string character = null, int steps = 10, bool cleanText = true)
        {
            try
            {
                var request = new SynthesizeRequest
                {
                    Text = text,
                    Engine = engine,
                    Character = character,
                    Steps = steps,
                    CleanText = cleanText
                };

                var resultPath = await _apiClient.SynthesizeToFileAsync(request, outputPath);
                GD.Print($"Audio saved to: {resultPath}");
            }
            catch (Exception e)
            {
                EmitSignal(SignalName.ErrorOccurred, $"Synthesize to file failed: {e.Message}");
            }
        }

        public void GetHealthCallback()
        {
            CallDeferred(nameof(GetHealthAsync));
        }

        public void GetEnginesCallback()
        {
            CallDeferred(nameof(GetEnginesAsync));
        }

        public void GetCharactersCallback()
        {
            CallDeferred(nameof(GetCharactersAsync));
        }

        public void GetCharacterDataCallback(string characterName)
        {
            CallDeferred(nameof(GetCharacterDataAsync), characterName);
        }

        public void GetCharacterImageCallback(string characterName)
        {
            CallDeferred(nameof(GetCharacterImageAsync), characterName);
        }

        public void SynthesizeAndPlayCallback(string text, string engine = null, string character = null, int steps = 10, bool cleanText = true)
        {
            CallDeferred(nameof(SynthesizeAndPlayAsync), text, engine, character, steps, cleanText);
        }

        public void SynthesizeToUrlCallback(string text, string engine = null, string character = null, int steps = 10, bool cleanText = true)
        {
            CallDeferred(nameof(SynthesizeToUrlAsync), text, engine, character, steps, cleanText);
        }

        public void SynthesizeToFileCallback(string text, string outputPath, string engine = null, string character = null, int steps = 10, bool cleanText = true)
        {
            CallDeferred(nameof(SynthesizeToFileAsync), text, outputPath, engine, character, steps, cleanText);
        }

        public async void UploadCharacterFromFilesAsync(string name, string voiceFilePath, string imageFilePath = null,
            string description = null, string personality = null, string knowledge = null, string style = null)
        {
            try
            {
                var response = await _apiClient.UploadCharacterFromFilesAsync(name, voiceFilePath, imageFilePath, description, personality, knowledge, style);
                EmitSignal(SignalName.CharacterUploaded, response);
                GD.Print($"Character uploaded successfully: {response.Message}");
            }
            catch (Exception e)
            {
                EmitSignal(SignalName.ErrorOccurred, $"Upload character from files failed: {e.Message}");
            }
        }

        public async void UploadCharacterAsync(UploadCharacterRequest request)
        {
            try
            {
                var response = await _apiClient.UploadCharacterAsync(request);
                EmitSignal(SignalName.CharacterUploaded, response);
                GD.Print($"Character uploaded successfully: {response.Message}");
            }
            catch (Exception e)
            {
                EmitSignal(SignalName.ErrorOccurred, $"Upload character failed: {e.Message}");
            }
        }

        public void UploadCharacterFromFilesCallback(string name, string voiceFilePath, string imageFilePath = null,
            string description = null, string personality = null, string knowledge = null, string style = null)
        {
            CallDeferred(nameof(UploadCharacterFromFilesAsync), name, voiceFilePath, imageFilePath, description, personality, knowledge, style);
        }

        public void UploadCharacterCallback(UploadCharacterRequest request)
        {
            CallDeferred(nameof(UploadCharacterAsync), request);
        }

        private AudioStream LoadAudioStreamFromData(byte[] audioData)
        {
            try
            {
                var tempPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"temp_audio_{System.Guid.NewGuid()}.wav");
                File.WriteAllBytes(tempPath, audioData);

                var file = FileAccess.Open(tempPath, FileAccess.ModeFlags.Read);
                if (file != null)
                {
                    var audioStreamWav = new AudioStreamWav();
                    var buffer = file.GetBuffer((long)file.GetLength());
                    file.Close();

                    audioStreamWav.Data = buffer;
                    audioStreamWav.Format = AudioStreamWav.FormatEnum.Format16Bits;
                    audioStreamWav.MixRate = 22050;
                    audioStreamWav.Stereo = false;

                    File.Delete(tempPath);
                    return audioStreamWav;
                }
            }
            catch (Exception e)
            {
                GD.PrintErr($"Failed to load audio stream: {e.Message}");
            }
            return null;
        }

        private void OnHttpRequestCompleted(long result, long responseCode, string[] headers, byte[] body)
        {
        }
    }
}