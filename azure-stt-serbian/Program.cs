using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;

namespace azure_stt_serbian
{
    internal class Program
    {
        // Azure Speech service configuration
        private static readonly string SubscriptionKey = ""; // Replace with your Azure Speech service key

        private static readonly string ServiceRegion = "northeurope"; // Replace with your Azure region (e.g., "westeurope")

        private static readonly string LanguageCode = "sr-RS"; // Serbian (Serbia): sr-RS; if you want to test English, change to: "en-US"
        private static readonly string LanguageName = "Serbian"; //Serbian, if you want to test English, change to: English

        private static async Task Main(string[] args)
        {
            Console.WriteLine($"=== Azure Speech-to-Text for {LanguageCode} ===");
            Console.WriteLine();
            Console.WriteLine($"This application will perform continuous speech recognition in {LanguageName}.");
            Console.WriteLine("Please ensure you have:");
            Console.WriteLine("1. A working microphone");
            Console.WriteLine("2. Valid Azure Speech service credentials configured");
            Console.WriteLine();
            Console.WriteLine("Instructions:");
            Console.WriteLine("- Press ENTER to start listening");
            Console.WriteLine($"- Speak in {LanguageName} ({LanguageCode}) into your microphone");
            Console.WriteLine("- Press ENTER again to stop recognition");
            Console.WriteLine($"- Whatever you say, when Serbian recognition is set, the confidence level will be: around 28.126%");
            Console.WriteLine();

            Console.Write("Press ENTER to start recognition...");
            Console.ReadLine();

            await RecognizeSpeechAsync();

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        private static async Task RecognizeSpeechAsync()
        {
            try
            {
                Console.OutputEncoding = Encoding.UTF8;
                Console.InputEncoding = Encoding.UTF8;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not set UTF-8 encoding: {ex.Message}");
                Console.WriteLine("International characters may not display correctly.");
            }

            try
            {
                // Create speech configuration
                var speechConfig = SpeechConfig.FromSubscription(SubscriptionKey, ServiceRegion);
                speechConfig.SpeechRecognitionLanguage = LanguageCode;
                speechConfig.OutputFormat = OutputFormat.Detailed;

                // Configure audio input from microphone
                using (var audioConfig = AudioConfig.FromDefaultMicrophoneInput())
                using (var speechRecognizer = new SpeechRecognizer(speechConfig, audioConfig))
                {
                    Console.WriteLine($"🎤 Listening for {LanguageName} speech... (Press ENTER to stop)");
                    Console.WriteLine("📝 Detailed recognition results:");
                    Console.WriteLine(new string('-', 80));

                    var finalTranscript = new StringBuilder();
                    var recognitionComplete = false;

                    // Handle recognition events
                    speechRecognizer.Recognizing += (s, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Result.Text))
                        {
                            Console.Write($"\r🔄 Recognizing: {e.Result.Text}");
                        }
                    };

                    speechRecognizer.Recognized += (s, e) =>
                    {
                        if (e.Result.Reason == ResultReason.RecognizedSpeech && !string.IsNullOrEmpty(e.Result.Text))
                        {
                            Console.WriteLine(); // New line after recognizing text
                            Console.WriteLine($"✅ Recognized: {e.Result.Text}");

                            // Get detailed results with confidence scores
                            var detailedResults = e.Result.Best();
                            if (detailedResults != null)
                            {
                                var resultsList = detailedResults.ToList();
                                if (resultsList.Count > 0)
                                {
                                    var bestResult = resultsList[0];
                                    var confidencePercentage = bestResult.Confidence * 100;
                                    Console.WriteLine($"📊 Confidence: {confidencePercentage:F8}%");
                                    Console.WriteLine($"📝 Text: {bestResult.Text}");
                                    Console.WriteLine($"🔧 Lexical: {bestResult.LexicalForm}");
                                }
                            }

                            finalTranscript.AppendLine(e.Result.Text);
                            Console.WriteLine(new string('-', 80));
                        }
                        else if (e.Result.Reason == ResultReason.NoMatch)
                        {
                            Console.WriteLine("\r❌ No speech recognized");
                        }
                    };

                    speechRecognizer.Canceled += (s, e) =>
                    {
                        Console.WriteLine();
                        Console.WriteLine($"❌ Recognition canceled: {e.Reason}");
                        if (e.Reason == CancellationReason.Error)
                        {
                            Console.WriteLine($"❌ Error details: {e.ErrorDetails}");
                            Console.WriteLine("💡 Hint: Check your Azure Speech service key and region settings.");
                        }
                        recognitionComplete = true;
                    };

                    speechRecognizer.SessionStopped += (s, e) =>
                    {
                        Console.WriteLine();
                        Console.WriteLine("🛑 Session stopped");
                        recognitionComplete = true;
                    };

                    // Start continuous recognition
                    await speechRecognizer.StartContinuousRecognitionAsync();

                    // Wait for user to press ENTER to stop
                    Console.ReadLine();

                    // Stop recognition
                    await speechRecognizer.StopContinuousRecognitionAsync();

                    // Wait a moment for all events to complete
                    while (!recognitionComplete)
                    {
                        await Task.Delay(100);
                    }

                    // Display final transcript
                    Console.WriteLine();
                    Console.WriteLine("📋 FINAL TRANSCRIPT:");
                    Console.WriteLine(new string('=', 80));
                    var finalText = finalTranscript.ToString().Trim();
                    if (!string.IsNullOrEmpty(finalText))
                    {
                        Console.WriteLine(finalText);

                        // Show completion message
                        Console.WriteLine();
                        Console.WriteLine("Final transcript completed with detailed confidence information shown above.");
                    }
                    else
                    {
                        Console.WriteLine("No speech was recognized.");
                    }
                    Console.WriteLine(new string('=', 80));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error occurred: {ex.Message}");
                Console.WriteLine();
                Console.WriteLine("💡 Troubleshooting tips:");
                Console.WriteLine("1. Ensure your Azure Speech service key is correct");
                Console.WriteLine("2. Verify your Azure region is correct");
                Console.WriteLine("3. Check your internet connection");
                Console.WriteLine("4. Make sure your microphone is working and not muted");
                Console.WriteLine("5. Make sure you have set the SubscriptionKey and ServiceRegion constants");
            }
        }
    }
}