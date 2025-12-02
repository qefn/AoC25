using System;
using System.Collections.Generic;

namespace AoC.Challenges;

public abstract class Challenge {
    public abstract IEnumerable<Action> Parts { get; }
}