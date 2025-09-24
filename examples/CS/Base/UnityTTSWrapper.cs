using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace TTSApi.Unity
{
    public class UnityTTSWrapper : MonoBehaviour
    {
        [SerializeField] private string serverUrl = "http://localhost:5000";
        [SerializeField] private AudioSource audioSource;

        private TTSApiClient _apiClient;

        public event Action<HealthResponse> OnHealthReceived;
        public event Action<EnginesResponse> OnEnginesReceived;
        public event Action<CharactersResponse> OnCharactersReceived;
        public event Action<CharacterData> OnCharacterDataReceived;
        public event Action<Texture2D> OnCharacterImageReceived;
        public event Action<AudioClip> OnAudioSynthesized;
        public event Action<SynthesizeUrlResponse> OnSynthesizeUrlReceived;
        public event Action<UploadCharacterResponse> OnCharacterUploaded;
        public event Action<string> OnError;

        private void Awake()
        {
            if (audioSource == null)
                audioSource = GetComponent<AudioSource>();

            _apiClient = new TTSApiClient(serverUrl);
        }

        private void OnDestroy()
        {
            _apiClient?.Dispose();
        }

        public void GetHealth()
        {
            StartCoroutine(GetHealthCoroutine());
        }

        public void GetEngines()
        {
            StartCoroutine(GetEnginesCoroutine());
        }

        public void GetCharacters()
        {
            StartCoroutine(GetCharactersCoroutine());
        }

        public void GetCharacterData(string characterName)
        {
            StartCoroutine(GetCharacterDataCoroutine(characterName));
        }

        public void GetCharacterImage(string characterName)
        {
            StartCoroutine(GetCharacterImageCoroutine(characterName));
        }

        public void SynthesizeAndPlay(string text, string engine = null, string character = null, int steps = 10, bool cleanText = true)
        {
            var request = new SynthesizeRequest
            {
                Text = text,
                Engine = engine,
                Character = character,
                Steps = steps,
                CleanText = cleanText
            };
            StartCoroutine(SynthesizeAndPlayCoroutine(request));
        }

        public void SynthesizeToUrl(string text, string engine = null, string character = null, int steps = 10, bool cleanText = true)
        {
            var request = new SynthesizeRequest
            {
                Text = text,
                Engine = engine,
                Character = character,
                Steps = steps,
                CleanText = cleanText
            };
            StartCoroutine(SynthesizeToUrlCoroutine(request));
        }

        public void SynthesizeToFile(string text, string outputPath, string engine = null, string character = null, int steps = 10, bool cleanText = true)
        {
            var request = new SynthesizeRequest
            {
                Text = text,
                Engine = engine,
                Character = character,
                Steps = steps,
                CleanText = cleanText
            };
            StartCoroutine(SynthesizeToFileCoroutine(request, outputPath));
        }

        public void UploadCharacterFromFiles(string name, string voiceFilePath, string imageFilePath = null,
            string description = null, string personality = null, string knowledge = null, string style = null)
        {
            StartCoroutine(UploadCharacterFromFilesCoroutine(name, voiceFilePath, imageFilePath, description, personality, knowledge, style));
        }

        public void UploadCharacter(UploadCharacterRequest request)
        {
            StartCoroutine(UploadCharacterCoroutine(request));
        }

        private IEnumerator GetHealthCoroutine()
        {
            using (var request = UnityWebRequest.Get($"{serverUrl}/health"))
            {
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    try
                    {
                        var response = JsonUtility.FromJson<HealthResponse>(request.downloadHandler.text);
                        OnHealthReceived?.Invoke(response);
                    }
                    catch (Exception e)
                    {
                        OnError?.Invoke($"Failed to parse health response: {e.Message}");
                    }
                }
                else
                {
                    OnError?.Invoke($"Health check failed: {request.error}");
                }
            }
        }

        private IEnumerator GetEnginesCoroutine()
        {
            using (var request = UnityWebRequest.Get($"{serverUrl}/tts/engines"))
            {
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    try
                    {
                        var response = JsonUtility.FromJson<EnginesResponse>(request.downloadHandler.text);
                        OnEnginesReceived?.Invoke(response);
                    }
                    catch (Exception e)
                    {
                        OnError?.Invoke($"Failed to parse engines response: {e.Message}");
                    }
                }
                else
                {
                    OnError?.Invoke($"Get engines failed: {request.error}");
                }
            }
        }

        private IEnumerator GetCharactersCoroutine()
        {
            using (var request = UnityWebRequest.Get($"{serverUrl}/tts/characters"))
            {
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    try
                    {
                        var response = JsonUtility.FromJson<CharactersResponse>(request.downloadHandler.text);
                        OnCharactersReceived?.Invoke(response);
                    }
                    catch (Exception e)
                    {
                        OnError?.Invoke($"Failed to parse characters response: {e.Message}");
                    }
                }
                else
                {
                    OnError?.Invoke($"Get characters failed: {request.error}");
                }
            }
        }

        private IEnumerator GetCharacterDataCoroutine(string characterName)
        {
            using (var request = UnityWebRequest.Get($"{serverUrl}/tts/character/data/{UnityWebRequest.EscapeURL(characterName)}"))
            {
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    try
                    {
                        var response = JsonUtility.FromJson<CharacterData>(request.downloadHandler.text);
                        OnCharacterDataReceived?.Invoke(response);
                    }
                    catch (Exception e)
                    {
                        OnError?.Invoke($"Failed to parse character data response: {e.Message}");
                    }
                }
                else
                {
                    OnError?.Invoke($"Get character data failed: {request.error}");
                }
            }
        }

        private IEnumerator GetCharacterImageCoroutine(string characterName)
        {
            using (var request = UnityWebRequestTexture.GetTexture($"{serverUrl}/tts/character/image/{UnityWebRequest.EscapeURL(characterName)}"))
            {
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    var texture = DownloadHandlerTexture.GetContent(request);
                    OnCharacterImageReceived?.Invoke(texture);
                }
                else
                {
                    OnError?.Invoke($"Get character image failed: {request.error}");
                }
            }
        }

        private IEnumerator SynthesizeAndPlayCoroutine(SynthesizeRequest synthesizeRequest)
        {
            var json = JsonUtility.ToJson(synthesizeRequest);
            var bodyData = System.Text.Encoding.UTF8.GetBytes(json);

            using (var request = new UnityWebRequest($"{serverUrl}/tts/synthesize", "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyData);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    var audioData = request.downloadHandler.data;
                    yield return StartCoroutine(LoadAudioClipFromData(audioData, clip =>
                    {
                        OnAudioSynthesized?.Invoke(clip);
                        if (audioSource != null)
                        {
                            audioSource.clip = clip;
                            audioSource.Play();
                        }
                    }));
                }
                else
                {
                    OnError?.Invoke($"Synthesize failed: {request.error}");
                }
            }
        }

        private IEnumerator SynthesizeToUrlCoroutine(SynthesizeRequest synthesizeRequest)
        {
            var json = JsonUtility.ToJson(synthesizeRequest);
            var bodyData = System.Text.Encoding.UTF8.GetBytes(json);

            using (var request = new UnityWebRequest($"{serverUrl}/tts/synthesize_url", "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyData);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    try
                    {
                        var response = JsonUtility.FromJson<SynthesizeUrlResponse>(request.downloadHandler.text);
                        OnSynthesizeUrlReceived?.Invoke(response);
                    }
                    catch (Exception e)
                    {
                        OnError?.Invoke($"Failed to parse synthesize URL response: {e.Message}");
                    }
                }
                else
                {
                    OnError?.Invoke($"Synthesize to URL failed: {request.error}");
                }
            }
        }

        private IEnumerator SynthesizeToFileCoroutine(SynthesizeRequest synthesizeRequest, string outputPath)
        {
            var json = JsonUtility.ToJson(synthesizeRequest);
            var bodyData = System.Text.Encoding.UTF8.GetBytes(json);

            using (var request = new UnityWebRequest($"{serverUrl}/tts/synthesize", "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyData);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    try
                    {
                        File.WriteAllBytes(outputPath, request.downloadHandler.data);
                        Debug.Log($"Audio saved to: {outputPath}");
                    }
                    catch (Exception e)
                    {
                        OnError?.Invoke($"Failed to save audio file: {e.Message}");
                    }
                }
                else
                {
                    OnError?.Invoke($"Synthesize to file failed: {request.error}");
                }
            }
        }

        private IEnumerator LoadAudioClipFromData(byte[] audioData, Action<AudioClip> onComplete)
        {
            var tempPath = Path.Combine(Application.temporaryCachePath, "temp_audio.wav");
            File.WriteAllBytes(tempPath, audioData);

            using (var request = UnityWebRequestMultimedia.GetAudioClip($"file://{tempPath}", AudioType.WAV))
            {
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    var clip = DownloadHandlerAudioClip.GetContent(request);
                    onComplete?.Invoke(clip);
                }
                else
                {
                    OnError?.Invoke($"Failed to load audio clip: {request.error}");
                }
            }

            if (File.Exists(tempPath))
                File.Delete(tempPath);
        }

        private IEnumerator UploadCharacterFromFilesCoroutine(string name, string voiceFilePath, string imageFilePath,
            string description, string personality, string knowledge, string style)
        {
            UploadCharacterRequest uploadRequest = null;

            try
            {
                if (!File.Exists(voiceFilePath))
                {
                    OnError?.Invoke($"Voice file not found: {voiceFilePath}");
                    yield break;
                }

                var voiceData = File.ReadAllBytes(voiceFilePath);
                var voiceExtension = Path.GetExtension(voiceFilePath).TrimStart('.');

                uploadRequest = new UploadCharacterRequest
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
                    var imageData = File.ReadAllBytes(imageFilePath);
                    var imageExtension = Path.GetExtension(imageFilePath).TrimStart('.');
                    uploadRequest.Image = Convert.ToBase64String(imageData);
                    uploadRequest.ImageExtension = imageExtension;
                }
            }
            catch (Exception e)
            {
                OnError?.Invoke($"Failed to prepare upload data: {e.Message}");
                yield break;
            }

            yield return StartCoroutine(UploadCharacterCoroutine(uploadRequest));
        }

        private IEnumerator UploadCharacterCoroutine(UploadCharacterRequest uploadRequest)
        {
            var json = JsonUtility.ToJson(uploadRequest);
            var bodyData = System.Text.Encoding.UTF8.GetBytes(json);

            using (var request = new UnityWebRequest($"{serverUrl}/tts/character/upload", "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyData);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    try
                    {
                        var response = JsonUtility.FromJson<UploadCharacterResponse>(request.downloadHandler.text);
                        OnCharacterUploaded?.Invoke(response);
                        Debug.Log($"Character uploaded successfully: {response.Message}");
                    }
                    catch (Exception e)
                    {
                        OnError?.Invoke($"Failed to parse upload response: {e.Message}");
                    }
                }
                else
                {
                    OnError?.Invoke($"Character upload failed: {request.error}");
                }
            }
        }
    }
}