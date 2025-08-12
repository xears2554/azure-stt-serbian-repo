# Azure Speech-to-Text for Serbian (sr-RS)

A simple console application for testing Azure Speech-to-Text with Serbian language support.

## Setup

1. **Azure Speech Service**: Create an Azure Speech service resource in the Azure portal
2. **Configuration**: Update the following constants in `Program.cs`:
   ```csharp
   private static readonly string SubscriptionKey = "YOUR_AZURE_SPEECH_KEY";
   private static readonly string ServiceRegion = "YOUR_AZURE_REGION"; // e.g., "westeurope"
   ```

## Usage

1. Run the application
2. Press ENTER to start listening
3. Speak in Serbian (sr-RS) into your microphone
4. Press ENTER again to stop recognition
5. View the final transcript with confidence scores

## Features

- Continuous speech recognition for Serbian language (sr-RS)
- Real-time recognition feedback
- Detailed confidence scores with 6 decimal precision
- Final transcript display
- Error handling and troubleshooting tips

## Requirements

- .NET Framework 4.8
- Working microphone
- Azure Speech service subscription
- Internet connection
