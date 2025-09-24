using System;
using System.CommandLine;
using System.IO;
using System.Threading.Tasks;

namespace TTSApi.CLI
{
    class Program
    {
        static async Task<int> Main(string[] args)
        {
            var rootCommand = new RootCommand("TTS API CLI Tool - Interact with the Flask TTS server");

            var urlOption = new Option<string>(
                "--url",
                getDefaultValue: () => "http://localhost:5000",
                description: "Base URL of the TTS server");

            rootCommand.AddGlobalOption(urlOption);

            var healthCommand = new Command("health", "Check server health");
            healthCommand.SetHandler(async (string url) =>
            {
                await CheckHealth(url);
            }, urlOption);

            var enginesCommand = new Command("engines", "List available TTS engines");
            enginesCommand.SetHandler(async (string url) =>
            {
                await ListEngines(url);
            }, urlOption);

            var charactersCommand = new Command("characters", "List available characters");
            charactersCommand.SetHandler(async (string url) =>
            {
                await ListCharacters(url);
            }, urlOption);

            var characterDataCommand = new Command("character-data", "Get character data");
            var characterNameOption = new Option<string>("--name", "Character name") { IsRequired = true };
            characterDataCommand.AddOption(characterNameOption);
            characterDataCommand.SetHandler(async (string url, string name) =>
            {
                await GetCharacterData(url, name);
            }, urlOption, characterNameOption);

            var characterImageCommand = new Command("character-image", "Save character image");
            var characterImageNameOption = new Option<string>("--name", "Character name") { IsRequired = true };
            var imageOutputOption = new Option<string>("--output", "Output file path") { IsRequired = true };
            characterImageCommand.AddOption(characterImageNameOption);
            characterImageCommand.AddOption(imageOutputOption);
            characterImageCommand.SetHandler(async (string url, string name, string output) =>
            {
                await SaveCharacterImage(url, name, output);
            }, urlOption, characterImageNameOption, imageOutputOption);

            var synthesizeCommand = new Command("synthesize", "Synthesize text to speech");
            var textOption = new Option<string>("--text", "Text to synthesize") { IsRequired = true };
            var outputOption = new Option<string>("--output", "Output WAV file path") { IsRequired = true };
            var engineOption = new Option<string>("--engine", "TTS engine to use");
            var characterOption = new Option<string>("--character", "Character voice to use");
            var stepsOption = new Option<int>("--steps", getDefaultValue: () => 10, "Quality steps (1-10)");
            var cleanTextOption = new Option<bool>("--clean", getDefaultValue: () => true, "Clean text before synthesis");

            synthesizeCommand.AddOption(textOption);
            synthesizeCommand.AddOption(outputOption);
            synthesizeCommand.AddOption(engineOption);
            synthesizeCommand.AddOption(characterOption);
            synthesizeCommand.AddOption(stepsOption);
            synthesizeCommand.AddOption(cleanTextOption);

            synthesizeCommand.SetHandler(async (string url, string text, string output, string engine, string character, int steps, bool clean) =>
            {
                await SynthesizeToFile(url, text, output, engine, character, steps, clean);
            }, urlOption, textOption, outputOption, engineOption, characterOption, stepsOption, cleanTextOption);

            var synthesizeUrlCommand = new Command("synthesize-url", "Synthesize text and get URL");
            synthesizeUrlCommand.AddOption(textOption);
            synthesizeUrlCommand.AddOption(engineOption);
            synthesizeUrlCommand.AddOption(characterOption);
            synthesizeUrlCommand.AddOption(stepsOption);
            synthesizeUrlCommand.AddOption(cleanTextOption);

            synthesizeUrlCommand.SetHandler(async (string url, string text, string engine, string character, int steps, bool clean) =>
            {
                await SynthesizeToUrl(url, text, engine, character, steps, clean);
            }, urlOption, textOption, engineOption, characterOption, stepsOption, cleanTextOption);

            var uploadCharacterCommand = new Command("upload-character", "Upload a new character with voice and image");
            var uploadNameOption = new Option<string>("--name", "Character name") { IsRequired = true };
            var uploadVoiceOption = new Option<string>("--voice", "Voice file path") { IsRequired = true };
            var uploadImageOption = new Option<string>("--image", "Image file path");
            var uploadDescriptionOption = new Option<string>("--description", "Character description");
            var uploadPersonalityOption = new Option<string>("--personality", "Character personality");
            var uploadKnowledgeOption = new Option<string>("--knowledge", "Character knowledge");
            var uploadStyleOption = new Option<string>("--style", "Character style");

            uploadCharacterCommand.AddOption(uploadNameOption);
            uploadCharacterCommand.AddOption(uploadVoiceOption);
            uploadCharacterCommand.AddOption(uploadImageOption);
            uploadCharacterCommand.AddOption(uploadDescriptionOption);
            uploadCharacterCommand.AddOption(uploadPersonalityOption);
            uploadCharacterCommand.AddOption(uploadKnowledgeOption);
            uploadCharacterCommand.AddOption(uploadStyleOption);

            uploadCharacterCommand.SetHandler(async (string url, string name, string voice, string image, string description, string personality, string knowledge, string style) =>
            {
                await UploadCharacterFromFiles(url, name, voice, image, description, personality, knowledge, style);
            }, urlOption, uploadNameOption, uploadVoiceOption, uploadImageOption, uploadDescriptionOption, uploadPersonalityOption, uploadKnowledgeOption, uploadStyleOption);

            rootCommand.AddCommand(healthCommand);
            rootCommand.AddCommand(enginesCommand);
            rootCommand.AddCommand(charactersCommand);
            rootCommand.AddCommand(characterDataCommand);
            rootCommand.AddCommand(characterImageCommand);
            rootCommand.AddCommand(synthesizeCommand);
            rootCommand.AddCommand(synthesizeUrlCommand);
            rootCommand.AddCommand(uploadCharacterCommand);

            return await rootCommand.InvokeAsync(args);
        }

        private static async Task CheckHealth(string url)
        {
            try
            {
                using var client = new TTSApiClient(url);
                var response = await client.GetHealthAsync();
                Console.WriteLine($"Status: {response.Status}");
                Console.WriteLine($"Service: {response.Service}");
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"Health check failed: {e.Message}");
            }
        }

        private static async Task ListEngines(string url)
        {
            try
            {
                using var client = new TTSApiClient(url);
                var response = await client.GetEnginesAsync();
                Console.WriteLine($"Default engine: {response.Default}");
                Console.WriteLine("Available engines:");
                foreach (var engine in response.Engines)
                {
                    Console.WriteLine($"  - {engine}");
                }
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"Failed to get engines: {e.Message}");
            }
        }

        private static async Task ListCharacters(string url)
        {
            try
            {
                using var client = new TTSApiClient(url);
                var response = await client.GetCharactersAsync();
                Console.WriteLine("Available characters:");
                foreach (var character in response.Characters)
                {
                    var voiceStatus = character.HasVoice ? "✓" : "✗";
                    Console.WriteLine($"  - {character.Name} (Voice: {voiceStatus})");
                    if (!string.IsNullOrEmpty(character.VoicePath))
                    {
                        Console.WriteLine($"    Voice path: {character.VoicePath}");
                    }
                }
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"Failed to get characters: {e.Message}");
            }
        }

        private static async Task GetCharacterData(string url, string name)
        {
            try
            {
                using var client = new TTSApiClient(url);
                var response = await client.GetCharacterDataAsync(name);
                Console.WriteLine($"Name: {response.Name}");
                Console.WriteLine($"Voice: {response.Voice ?? "N/A"}");
                Console.WriteLine($"Description: {response.Description ?? "N/A"}");
                if (!string.IsNullOrEmpty(response.Image))
                {
                    Console.WriteLine("Image: [Base64 data available]");
                }
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"Failed to get character data: {e.Message}");
            }
        }

        private static async Task SaveCharacterImage(string url, string name, string outputPath)
        {
            try
            {
                using var client = new TTSApiClient(url);
                var imageData = await client.GetCharacterImageAsync(name);
                await File.WriteAllBytesAsync(outputPath, imageData);
                Console.WriteLine($"Character image saved to: {outputPath}");
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"Failed to save character image: {e.Message}");
            }
        }

        private static async Task SynthesizeToFile(string url, string text, string outputPath, string engine, string character, int steps, bool cleanText)
        {
            try
            {
                using var client = new TTSApiClient(url);
                var request = new SynthesizeRequest
                {
                    Text = text,
                    Engine = engine,
                    Character = character,
                    Steps = steps,
                    CleanText = cleanText
                };

                var resultPath = await client.SynthesizeToFileAsync(request, outputPath);
                Console.WriteLine($"Audio synthesized and saved to: {resultPath}");
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"Failed to synthesize audio: {e.Message}");
            }
        }

        private static async Task SynthesizeToUrl(string url, string text, string engine, string character, int steps, bool cleanText)
        {
            try
            {
                using var client = new TTSApiClient(url);
                var request = new SynthesizeRequest
                {
                    Text = text,
                    Engine = engine,
                    Character = character,
                    Steps = steps,
                    CleanText = cleanText
                };

                var response = await client.SynthesizeToUrlAsync(request);
                Console.WriteLine($"Success: {response.Success}");
                Console.WriteLine($"Audio path: {response.AudioPath}");
                Console.WriteLine($"Filename: {response.Filename}");
                Console.WriteLine($"Engine: {response.Engine}");
                Console.WriteLine($"Character: {response.Character ?? "Default"}");
                Console.WriteLine($"Steps: {response.Steps}");
                Console.WriteLine($"Text: {response.Text}");
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"Failed to synthesize audio: {e.Message}");
            }
        }

        private static async Task UploadCharacterFromFiles(string url, string name, string voiceFilePath, string imageFilePath,
            string description, string personality, string knowledge, string style)
        {
            try
            {
                using var client = new TTSApiClient(url);
                var response = await client.UploadCharacterFromFilesAsync(name, voiceFilePath, imageFilePath, description, personality, knowledge, style);

                Console.WriteLine($"Success: {response.Success}");
                Console.WriteLine($"Message: {response.Message}");
                Console.WriteLine($"Character name: {response.Character.Name}");
                Console.WriteLine($"Directory: {response.Directory}");
                Console.WriteLine($"Voice file: {response.VoiceFile}");
                if (!string.IsNullOrEmpty(response.ImageFile))
                {
                    Console.WriteLine($"Image file: {response.ImageFile}");
                }
                Console.WriteLine($"Description: {response.Character.Description ?? "N/A"}");
                Console.WriteLine($"Personality: {response.Character.Personality ?? "N/A"}");
                Console.WriteLine($"Knowledge: {response.Character.Knowledge ?? "N/A"}");
                Console.WriteLine($"Style: {response.Character.Style ?? "N/A"}");
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"Failed to upload character: {e.Message}");
            }
        }
    }
}