# UAI Chatbot WebSocket Web Client

A complete HTML/JavaScript web client for testing the UAI Chatbot WebSocket server. Provides a modern chat interface with real-time audio playback, microphone input, and live transcription.

## Features

### 🔗 Real-Time Communication
- **WebSocket Connection**: Instant bidirectional communication
- **Live Status Indicator**: Visual connection status with color coding
- **Auto-Reconnection**: Automatic reconnection with configurable delay
- **Keepalive Pings**: Maintains connection stability

### 💬 Chat Interface
- **Modern UI**: Clean, responsive chat interface
- **Real-Time Streaming**: Tokens appear as they're generated
- **Typing Indicators**: Visual feedback during AI response generation
- **Message History**: Persistent chat conversation
- **Timestamp Display**: Time stamps for all messages

### 🎵 Audio Features
- **Word-Level Playback**: Individual word audio with queued playback
- **Volume Control**: Adjustable audio volume with visual feedback
- **Play/Pause Controls**: Manual audio control
- **Audio Queue**: Smart queuing system for smooth word-by-word playback
- **Format Support**: WAV audio decoding and playback

### 🎤 Microphone Integration
- **Device Selection**: Choose from available microphone devices
- **Real-Time Transcription**: Live speech-to-text conversion
- **Voice Level Indicator**: Visual microphone input level
- **Audio Streaming**: Continuous audio streaming to server
- **Transcript Display**: Live transcription results

### ⚙️ Configuration
- **Character Selection**: Choose from available AI characters
- **System Prompts**: Custom system prompt configuration
- **Engine Settings**: Configurable ASR, Chat, and TTS engines
- **Real-Time Updates**: Instant configuration updates

## Quick Start

### 1. Prerequisites
- Modern web browser (Chrome, Firefox, Safari, Edge)
- WebSocket-enabled browser
- Microphone access for transcription features

### 2. Start the WebSocket Server
```bash
# Start the WebSocket server first
python3 websocket.py
```

### 3. Open the Web Client
```bash
# Serve the HTML file
# Option 1: Simple HTTP server
python3 -m http.server 5000

# Option 2: Open directly in browser
open index.html  # macOS
start index.html  # Windows
xdg-open index.html  # Linux
```

### 4. Access the Interface
Navigate to: `http://localhost:5000` (if using HTTP server) or open `index.html` directly

## Usage Guide

### Connecting to Server

1. **Set Server URL**: Default is `ws://localhost:5000`
2. **Click Connect**: Green indicator shows successful connection
3. **Configure Settings**: Set character, system prompt, and engines
4. **Start Chatting**: Type messages and receive real-time responses

### Audio Controls

#### Playing Audio
- **Auto-Play**: Word-level audio plays automatically
- **Play/Pause**: Manual control over audio playback
- **Volume**: Adjust volume with slider (0-100%)
- **Stop**: Clear audio queue and stop playback

#### Audio Queue System
- Words are queued as they arrive from the server
- Small gaps between words for natural speech flow
- Visual feedback shows current playing word
- Queue status displayed in audio info panel

### Microphone Features

#### Setup
1. **Select Device**: Choose microphone from dropdown
2. **Grant Permissions**: Allow microphone access when prompted
3. **Start Recording**: Click microphone button to begin
4. **Monitor Level**: Watch input level indicator

#### Real-Time Transcription
- Audio is streamed continuously to server
- Transcription appears in real-time
- Voice activity detection on server side
- Transcript results shown in dedicated panel

### Configuration Options

#### Character Settings
- **Character**: Select from available AI characters
- **System Prompt**: Custom instructions for AI behavior
- **Update Config**: Apply changes to server

#### Engine Configuration
- **ASR Engine**: Speech recognition engine
- **Chat Engine**: Language model for responses
- **TTS Engine**: Text-to-speech synthesis

## Interface Layout

### Header Section
- **Title**: Application name and branding
- **Status Indicator**: Connection status with color coding
- **Status Text**: Detailed connection information

### Sidebar (Left Panel)
- **Connection Controls**: Server URL and connect/disconnect
- **Configuration**: Character and prompt settings
- **Audio Controls**: Volume, play/pause, stop
- **Microphone**: Device selection and recording controls

### Chat Area (Right Panel)
- **Message History**: Scrollable chat conversation
- **Typing Indicator**: Shows when AI is responding
- **Input Field**: Message composition with auto-resize
- **Send Button**: Submit messages to AI

## Browser Compatibility

### Supported Browsers
- **Chrome/Chromium**: Full feature support
- **Firefox**: Full feature support
- **Safari**: Full feature support (some codec limitations)
- **Edge**: Full feature support

### Required Features
- **WebSocket Support**: Modern browser requirement
- **Web Audio API**: For audio playback and processing
- **MediaDevices API**: For microphone access
- **Base64 Encoding**: For audio data transmission

### Mobile Support
- **Responsive Design**: Adapts to mobile screens
- **Touch Friendly**: Large buttons and touch targets
- **Limited Features**: Some audio features may be restricted

## Troubleshooting

### Connection Issues
```
Problem: Cannot connect to WebSocket server
Solution:
1. Verify server is running on correct port
2. Check server URL (ws:// not http://)
3. Ensure no firewall blocking WebSocket connections
4. Try different port if 5000 is in use
```

### Audio Problems
```
Problem: No audio playback
Solution:
1. Check browser audio permissions
2. Verify volume is not muted
3. Try different audio format/engine
4. Check browser console for audio errors
```

### Microphone Issues
```
Problem: Microphone not working
Solution:
1. Grant microphone permissions
2. Check device selection
3. Verify microphone is not used by other apps
4. Try different microphone device
```

### Performance Issues
```
Problem: Lag or delayed responses
Solution:
1. Check network connection
2. Verify server performance
3. Reduce audio quality if needed
4. Close other browser tabs
```

## Development

### File Structure
```
index.html          # Main application file
README.md          # This documentation
```

### Key JavaScript Functions

#### WebSocket Management
- `connect()` - Establish WebSocket connection
- `disconnect()` - Close connection gracefully
- `handleServerMessage()` - Process incoming messages

#### Audio Processing
- `playWordAudio()` - Queue and play word audio
- `playNextAudio()` - Process audio queue
- `initializeAudio()` - Setup Web Audio API

#### Microphone Handling
- `startMicrophone()` - Begin audio capture
- `processMicrophoneAudio()` - Stream audio to server
- `updateMicrophoneLevel()` - Visual level indicator

#### Chat Interface
- `sendMessage()` - Send chat message
- `addMessage()` - Add message to chat history
- `updateCurrentMessage()` - Real-time message updates

### Customization

#### Styling
All styles are embedded in the HTML file for easy customization:
- **Colors**: Modify CSS variables for theme changes
- **Layout**: Adjust flexbox properties for different layouts
- **Responsive**: Media queries for mobile optimization

#### Configuration
Default settings can be modified in JavaScript:
```javascript
// Default server URL
serverUrl: "ws://localhost:5000"

// Audio settings
audioChunkDuration: 0.1  // 100ms chunks
micSampleRate: 16000     // 16kHz sample rate

// UI settings
reconnectDelay: 5000     // 5 second reconnection delay
```

## Security Considerations

### Browser Security
- **HTTPS Required**: Use HTTPS for production deployments
- **Origin Validation**: Server should validate connection origins
- **Input Sanitization**: All user inputs are properly escaped

### Privacy
- **Microphone Access**: Clearly indicate when recording
- **Data Transmission**: Audio data is transmitted to server
- **Local Storage**: No sensitive data stored locally

### Best Practices
- **Error Handling**: Comprehensive error handling throughout
- **Resource Cleanup**: Proper cleanup of audio resources
- **Permission Requests**: Clear permission request flows

## Performance Optimization

### Audio Processing
- **Queue Management**: Efficient audio queue processing
- **Memory Management**: Proper cleanup of audio buffers
- **Codec Optimization**: Efficient audio encoding/decoding

### Network Efficiency
- **Binary Data**: Base64 encoding for audio transmission
- **Compression**: Consider implementing audio compression
- **Batching**: Efficient message batching when possible

### UI Responsiveness
- **Async Processing**: Non-blocking audio operations
- **Virtual Scrolling**: For large chat histories
- **Debouncing**: Input debouncing for better performance

## License

This example is provided as-is for testing and development purposes. Refer to the main project license for usage terms.