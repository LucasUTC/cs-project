#nullable disable
using System;

namespace gameManager
{
    //Small shared dice roller so the whole game uses one Random.
    public static class Dice
    {
        private static readonly Random rng = new Random();

        // true with the given probability (0.0 - 1.0)
        public static bool Chance(double probability)
        {
            return rng.NextDouble() < probability;
        }

        // random int from minInclusive up to (but not including) maxExclusive
        public static int Range(int minInclusive, int maxExclusive)
        {
            return rng.Next(minInclusive, maxExclusive);
        }
    }
}
