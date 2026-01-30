/*
 * CPS*3330*01
 * Unit 2 AS1 Lab # 2
 * 
 * Task 4 & 5 - Source Code (Library)
 * 
 *  Group Names:
 *      Alec Samonte
 *      Joseph Negron
 *      Nereo Noblega
 *      
 *  Code Description:
 *  
 *          Created a library where we import OpenAI, specifically the
 *      OpenAi.Audio namespace, so we can use the classes and methods
 *      related to audio. We are doing speech to text, or in this case
 *      audio from an .mp3 file (music file) and transcribing the 
 *      lyrics into text on the console.
 */

using OpenAI;
using OpenAI.Audio;
using System;
using System.IO;

namespace ClassLibrary2
{
    public class Class2
    {
        private readonly string _apiKey;

#pragma warning disable OPENAI001
        private const string AudioModel = "gpt-4o-transcribe";

        public Class2(string? apiKey = null)
        {
            /* Had to remove hard coded apiKey to push into github.
               Can replace 'Environ..' with apiKey.
            */
            _apiKey = apiKey ?? Environment.GetEnvironmentVariable("OPEN_API_KEY")
            ?? throw new InvalidOperationException("OPENAI_API_KEY not set");
        }

        public string Transcribe(string audioFilePath)
        {
            // Create the main OpenAI client with given apiKey.
            var client = new OpenAIClient(_apiKey);

            // Create the AudioClient with chosen gpt model.
            AudioClient audioClient = client.GetAudioClient(AudioModel);

            // Perform the transcription (audio to text).
            var result = audioClient.TranscribeAudio(audioFilePath);

            // Unwrap the transcription object.
            var transcription = result.Value;

            // Return the text.
            return transcription.Text;
        }
    }
}

