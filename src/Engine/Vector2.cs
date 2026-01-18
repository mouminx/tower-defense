using System;

namespace IdleTowerDefense.Engine
{
    public readonly struct Vector2
    {
        public float X { get; }
        public float Y { get; }

        public Vector2(float x, float y)
        {
            X = x;
            Y = y;
        }

        public static Vector2 operator +(Vector2 a, Vector2 b)
        {
            return new Vector2(a.X + b.X, a.Y + b.Y);
        }

        public static Vector2 operator -(Vector2 a, Vector2 b)
        {
            return new Vector2(a.X - b.X, a.Y - b.Y);
        }

        public static Vector2 operator *(Vector2 a, float scalar)
        {
            return new Vector2(a.X * scalar, a.Y * scalar);
        }

        public float LengthSquared()
        {
            return X * X + Y * Y;
        }

        public Vector2 Normalized()
        {
            float lenSq = LengthSquared();
            if (lenSq < 0.000001f)
            {
                return new Vector2(0, 0);
            }

            float invLen = 1.0f / (float)Math.Sqrt(lenSq);
            return new Vector2(X * invLen, Y * invLen);
        }
    }
}
