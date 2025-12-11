using System;
using System.Collections.Generic;
using System.Linq;

namespace AoC.Challenges;

public class Challenge2 : Challenge {
    public override IEnumerable<Action> Parts => [Part1, Part2];

    private static void Part1() {
        // string inputString = ChallengeInputs.Challenge2Test;
        string inputString = ChallengeInputs.Challenge2;
        IEnumerable<Tuple<long, long>> idRanges = inputString.Split(",").Select(range => {
            string[] strings = range.Split("-");
            return new Tuple<long, long>(long.Parse(strings[0]), long.Parse(strings[1]));
        });
        long result = 0;

        foreach (Tuple<long, long> idRange in idRanges) {
            for (long id = idRange.Item1; id <= idRange.Item2; id++) {
                string idString = id.ToString();
                if (idString.Length % 2 != 0) {
                    continue;
                }
                int idLengthHalf = idString.Length / 2;
                if (idString.Substring(0, idLengthHalf) == idString.Substring(idLengthHalf)) {
                    result += id;
                }
            }
        }
        
        Console.WriteLine($"Part 1: The sum of invalid ids is: {result}");
    }
    
    private static void Part2() {
        // string inputString = ChallengeInputs.Challenge2Test;
        string inputString = ChallengeInputs.Challenge2;
        IEnumerable<Tuple<long, long>> idRanges = inputString.Split(",").Select(range => {
            string[] strings = range.Split("-");
            return new Tuple<long, long>(long.Parse(strings[0]), long.Parse(strings[1]));
        });
        long result = 0;

        foreach (Tuple<long, long> idRange in idRanges) {
            for (long id = idRange.Item1; id <= idRange.Item2; id++) {
                string idString = id.ToString();
                int lengthToCheck = 1;
                while (lengthToCheck <= idString.Length / 2) {
                    if (idString.Length % lengthToCheck != 0) {
                        lengthToCheck++;
                        continue;
                    }

                    string idPartToCheck = idString.Substring(0, lengthToCheck);
                    if (idString.Chunk(lengthToCheck).All(chunk => new string(chunk) == idPartToCheck)) {
                        result += id;
                        break;
                    }
                    lengthToCheck++;
                }
            }
        }
        
        Console.WriteLine($"Part 2: The sum of invalid ids is: {result}");
    }
}