# TTS API C# Client

This directory contains C# client libraries for interacting with the Flask TTS server, designed to work with Unity, Godot, and as a standalone CLI tool.

## Files

- **TTSApiClient.cs** - Core async HTTP client for the TTS API
- **UnityTTSWrapper.cs** - Unity-specific wrapper with coroutines and events
- **GodotTTSWrapper.cs** - Godot-specific wrapper with signals and async methods
- **TTSCliTool.cs** - Command-line interface tool
- **TTSCliTool.csproj** - Project file for building the CLI tool

## Usage

### Unity

```csharp
// Add UnityTTSWrapper component to a GameObject
var ttsWrapper = gameObject.AddComponent<UnityTTSWrapper>();

// Subscribe to events
ttsWrapper.OnAudioSynthesized += (audioClip) => {
    // Handle synthesized audio
};

ttsWrapper.OnError += (error) => {
    Debug.LogError($"TTS Error: {error}");
};

// Synthesize and play audio
ttsWrapper.SynthesizeAndPlay("Hello world!", character: "Alice");
```

### Godot

```csharp
// Add GodotTTSWrapper node to scene
var ttsWrapper = GetNode<GodotTTSWrapper>("TTSWrapper");

// Connect signals
ttsWrapper.AudioSynthesized += OnAudioSynthesized;
ttsWrapper.ErrorOccurred += OnError;

// Synthesize and play audio
ttsWrapper.SynthesizeAndPlayCallback("Hello world!", character: "Alice");

private void OnAudioSynthesized(AudioStream audioStream)
{
    // Handle synthesized audio
}

private void OnError(string error)
{
    GD.PrintErr($"TTS Error: {error}");
}
```

### Standalone C# Application

```csharp
using var client = new TTSApiClient("http://localhost:5000");

// Check server health
var health = await client.GetHealthAsync();

// Get available engines
var engines = await client.GetEnginesAsync();

// Synthesize speech
var request = new SynthesizeRequest
{
    Text = "Hello world!",
    Character = "Alice",
    Steps = 10
};

// Get audio data
var audioData = await client.SynthesizeToAudioAsync(request);

// Or save to file
await client.SynthesizeToFileAsync(request, "output.wav");

// Upload a character
var uploadRequest = new UploadCharacterRequest
{
    Name = "My Character",
    Voice = Convert.ToBase64String(File.ReadAllBytes("voice.wav")),
    VoiceExtension = "wav",
    Image = Convert.ToBase64String(File.ReadAllBytes("character.png")),
    ImageExtension = "png",
    Description = "A custom character",
    Personality = "Friendly and energetic"
};

var uploadResponse = await client.UploadCharacterAsync(uploadRequest);

// Or upload from files directly
var uploadResponse2 = await client.UploadCharacterFromFilesAsync(
    "Another Character",
    "voice.wav",
    "character.png",
    description: "Another custom character"
);
```

### CLI Tool

Build the CLI tool:
```bash
dotnet build TTSCliTool.csproj
```

Usage examples:
```bash
# Check server health
./tts-cli health

# List available engines
./tts-cli engines

# List characters
./tts-cli characters

# Synthesize text to file
./tts-cli synthesize --text "Hello world" --output "hello.wav" --character "Alice"

# Synthesize with custom server URL
./tts-cli synthesize --url "http://192.168.1.100:5000" --text "Hello" --output "hello.wav"

# Get character image
./tts-cli character-image --name "Alice" --output "alice.png"

# Upload a character
./tts-cli upload-character --name "My Character" --voice "voice.wav" --image "character.png" --description "A custom character"
```

## API Endpoints Covered

- `GET /health` - Server health check
- `GET /tts/engines` - List available TTS engines
- `GET /tts/characters` - List available characters
- `GET /tts/character/data/{name}` - Get character data
- `GET /tts/character/image/{name}` - Get character image
- `POST /tts/synthesize` - Synthesize text to audio (returns WAV file)
- `POST /tts/synthesize_url` - Synthesize text and return file path
- `POST /tts/character/upload` - Upload a new character with voice and image

## Features

- **Non-blocking**: All operations are async to avoid blocking UI threads
- **Cross-platform**: Works with Unity, Godot, and standalone .NET applications
- **Error handling**: Comprehensive error handling with events/signals
- **Flexible**: Supports all server parameters (engine, character, steps, text cleaning)
- **Character management**: Upload and manage custom character voices
- **CLI ready**: Can be wrapped as a command-line tool for automation

## Requirements

- .NET 6.0 or later for standalone/CLI usage
- Unity 2021.3+ for Unity wrapper
- Godot 4.0+ with C# support for Godot wrapper