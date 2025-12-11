using System;
using System.Collections.Generic;
using System.Linq;
using AoC.Challenges;

internal class Program {
    private static List<Challenge> challenges = [new Challenge1(), new Challenge2()];
    
    public static void Main(string[] args) {
        Console.WriteLine($"Which challenge do you want to run? [1-{challenges.Count}]");
        string? challengeIndexString = Console.ReadLine();
        if (string.IsNullOrEmpty(challengeIndexString)) {
            challengeIndexString = challenges.Count.ToString();
        }
        if (!int.TryParse(challengeIndexString, out int challengeIndex)) {
            Console.Error.WriteLine("You must enter a valid number as index.");
            Environment.Exit(1);
        }

        challengeIndex--;
        if (challengeIndex < 0 || challengeIndex >= challenges.Count) {
            Console.Error.WriteLine("Challenge index is out of range.");
        }
        
        Challenge challenge = challenges[challengeIndex];
        
        Console.WriteLine($"Which part do you want to run? [1-{challenge.Parts.Count()}]");
        string? partIndexString = Console.ReadLine();
        if (string.IsNullOrEmpty(partIndexString)) {
            partIndexString = challenge.Parts.Count().ToString();
        }

        if (!int.TryParse(partIndexString, out int partIndex)) {
            Console.Error.WriteLine("You must enter a valid number as index.");
            Environment.Exit(1);
        }
        partIndex--;
        if (partIndex < 0 || partIndex >= challenge.Parts.Count()) {
            Console.Error.WriteLine("Part index is out of range.");
            Environment.Exit(1);
        }

        challenge.Parts.ElementAt(partIndex)();
        Console.WriteLine("Done.");
    }
}