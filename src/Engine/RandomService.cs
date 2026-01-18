using System;

namespace IdleTowerDefense.Engine
{
    public sealed class RandomService
    {
        private readonly Random _random;

        public RandomService(int? seed = null)
        {
            _random = seed.HasValue ? new Random(seed.Value) : new Random();
        }

        public float NextFloat()
        {
            return (float)_random.NextDouble();
        }

        public float NextFloat(float min, float max)
        {
            return min + (max - min) * NextFloat();
        }

        public int NextInt(int min, int max)
        {
            return _random.Next(min, max);
        }
    }
}
