using System;
using System.Collections.Generic;
using System.Linq;

namespace AoC.Challenges;

public class Challenge1 : Challenge {
    public override IEnumerable<Action> Parts => [Part1];
    
    private void Part1() {
        int part1 = 0;
        int part2 = 0;
        LinkedList<int> numbers = new LinkedList<int>();
        for (int i = 0; i < 100; i++) {
            numbers.AddLast(i);
        }
        LinkedListNode<int>? current = numbers.Find(50);
        // string inputString = ChallengeInputs.Challenge1Test;
        string inputString = ChallengeInputs.Challenge1;
        string[] inputLines = inputString.Split(Environment.NewLine);
        IEnumerable<Tuple<string, int>> rotations = inputLines.Select(line => new Tuple<string, int>(line[0].ToString(), int.Parse(line.Substring(1))));
        foreach (Tuple<string, int> rotation in rotations) {
            if (rotation.Item1 == "L") {
                for (int i = 0; i < rotation.Item2; i++) {
                    current = current?.Previous ?? numbers.Last;
                    if (current?.Value == 0) {
                        part2++;
                    }
                }
            } else {
                for (int i = 0; i < rotation.Item2; i++) {
                    current = current?.Next ?? numbers.First;
                    if (current?.Value == 0) {
                        part2++;
                    }
                }
            }

            if (current?.Value == 0) {
                part1++;
            }
        }
        Console.WriteLine($"Part1: The dial ended up at 0 {part1} times after a rotation.");
        Console.WriteLine($"Part2: The dial moved over 0 {part2} times during all rotations.");
    }
    
    
}