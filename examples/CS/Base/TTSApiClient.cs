using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TTSApi
{
    public class TTSApiClient : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private bool _disposed = false;

        public TTSApiClient(string baseUrl = "http://localhost:5000")
        {
            _baseUrl = baseUrl.TrimEnd('/');
            _httpClient = new HttpClient();
        }

        public async Task<HealthResponse> GetHealthAsync()
        {
            var response = await _httpClient.GetStringAsync($"{_baseUrl}/health");
            return JsonSerializer.Deserialize<HealthResponse>(response);
        }

        public async Task<EnginesResponse> GetEnginesAsync()
        {
            var response = await _httpClient.GetStringAsync($"{_baseUrl}/tts/engines");
            return JsonSerializer.Deserialize<EnginesResponse>(response);
        }

        public async Task<CharactersResponse> GetCharactersAsync()
        {
            var response = await _httpClient.GetStringAsync($"{_baseUrl}/tts/characters");
            return JsonSerializer.Deserialize<CharactersResponse>(response);
        }

        public async Task<CharacterData> GetCharacterDataAsync(string characterName)
        {
            var response = await _httpClient.GetStringAsync($"{_baseUrl}/tts/character/data/{Uri.EscapeDataString(characterName)}");
            return JsonSerializer.Deserialize<CharacterData>(response);
        }

        public async Task<byte[]> GetCharacterImageAsync(string characterName)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/tts/character/image/{Uri.EscapeDataString(characterName)}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }

        public async Task<byte[]> SynthesizeToAudioAsync(SynthesizeRequest request)
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}/tts/synthesize", content);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsByteArrayAsync();
        }

        public async Task<SynthesizeUrlResponse> SynthesizeToUrlAsync(SynthesizeRequest request)
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}/tts/synthesize_url", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<SynthesizeUrlResponse>(responseContent);
        }

        public async Task<string> SynthesizeToFileAsync(SynthesizeRequest request, string outputPath)
        {
            var audioData = await SynthesizeToAudioAsync(request);
            await File.WriteAllBytesAsync(outputPath, audioData);
            return outputPath;
        }

        public async Task<UploadCharacterResponse> UploadCharacterAsync(UploadCharacterRequest request)
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}/tts/character/upload", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<UploadCharacterResponse>(responseContent);
        }

        public async Task<UploadCharacterResponse> UploadCharacterFromFilesAsync(
            string name,
            string voiceFilePath,
            string imageFilePath = null,
            string description = null,
            string personality = null,
            string knowledge = null,
            string style = null)
        {
            if (!File.Exists(voiceFilePath))
                throw new FileNotFoundException($"Voice file not found: {voiceFilePath}");

            var voiceData = await File.ReadAllBytesAsync(voiceFilePath);
            var voiceExtension = Path.GetExtension(voiceFilePath).TrimStart('.');

            var request = new UploadCharacterRequest
            {
                Name = name,
                Voice = Convert.ToBase64String(voiceData),
                VoiceExtension = voiceExtension,
                Description = description,
                Personality = personality,
                Knowledge = knowledge,
                Style = style
            };

            if (!string.IsNullOrEmpty(imageFilePath) && File.Exists(imageFilePath))
            {
                var imageData = await File.ReadAllBytesAsync(imageFilePath);
                var imageExtension = Path.GetExtension(imageFilePath).TrimStart('.');
                request.Image = Convert.ToBase64String(imageData);
                request.ImageExtension = imageExtension;
            }

            return await UploadCharacterAsync(request);
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _httpClient?.Dispose();
                _disposed = true;
            }
        }
    }

    public class SynthesizeRequest
    {
        public string Text { get; set; }
        public string Engine { get; set; } = null;
        public string Character { get; set; } = null;
        public int Steps { get; set; } = 10;
        public bool CleanText { get; set; } = true;
    }

    public class HealthResponse
    {
        public string Status { get; set; }
        public string Service { get; set; }
    }

    public class EnginesResponse
    {
        public List<string> Engines { get; set; }
        public string Default { get; set; }
    }

    public class CharactersResponse
    {
        public List<CharacterInfo> Characters { get; set; }
    }

    public class CharacterInfo
    {
        public string Name { get; set; }
        public bool HasVoice { get; set; }
        public string VoicePath { get; set; }
    }

    public class CharacterData
    {
        public string Name { get; set; }
        public string Voice { get; set; }
        public string Image { get; set; }
        public string Description { get; set; }
        public string Personality { get; set; }
        public string Knowledge { get; set; }
        public string Style { get; set; }
    }

    public class SynthesizeUrlResponse
    {
        public bool Success { get; set; }
        public string AudioPath { get; set; }
        public string Filename { get; set; }
        public string Text { get; set; }
        public string Engine { get; set; }
        public string Character { get; set; }
        public int Steps { get; set; }
    }

    public class UploadCharacterRequest
    {
        public string Name { get; set; }
        public string Voice { get; set; }
        public string VoiceExtension { get; set; }
        public string Image { get; set; } = null;
        public string ImageExtension { get; set; } = null;
        public string Description { get; set; } = null;
        public string Personality { get; set; } = null;
        public string Knowledge { get; set; } = null;
        public string Style { get; set; } = null;
    }

    public class UploadCharacterResponse
    {
        public bool Success { get; set; }
        public CharacterData Character { get; set; }
        public string Directory { get; set; }
        public string VoiceFile { get; set; }
        public string ImageFile { get; set; }
        public string Message { get; set; }
    }

    public class ApiErrorResponse
    {
        public string Error { get; set; }
        public List<string> AvailableEngines { get; set; }
        public List<string> AvailableCharacters { get; set; }
    }
}