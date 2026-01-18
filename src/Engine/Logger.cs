using System;

namespace IdleTowerDefense.Engine
{
    public sealed class Logger
    {
        public void Info(string message)
        {
            Console.WriteLine("[INFO] " + message);
        }

        public void Warn(string message)
        {
            Console.WriteLine("[WARN] " + message);
        }

        public void Error(string message)
        {
            Console.WriteLine("[ERROR] " + message);
        }
    }
}
