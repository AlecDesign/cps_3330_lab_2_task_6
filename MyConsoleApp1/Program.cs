/*
 * CPS*3330*01
 * Unit 2 AS1 Lab # 2
 * 
 * Task 4 & 5 - Source Code (Program.cs)
 * 
 *  Group Names:
 *      Alec Samonte
 *      Joseph Negron
 *      Nereo Noblega
 */

// Import our created Library.
using ClassLibrary2;

class Program
{
    static void Main()
    {   
        // Retrieve the value, cannot be null.
        string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")!;

        // Write Title Description to console.
        Console.WriteLine("=== Test 1: Transcription (Audio to Text) ===");

        // New instance of Class2() to transcribe.
        var transcriber = new Class2();

        // Call transcribe method, with our audio file as the argument value.
        Console.WriteLine(transcriber.Transcribe("Owl City - Fireflies (Official Music Video).wav"));

        // Names within our group.
        Console.WriteLine("\nGroup Names: \n\tAlec Samonte\n\tJoseph Negron\n\tNereo Noblega");
    }
}

