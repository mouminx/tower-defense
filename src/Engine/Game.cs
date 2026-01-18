namespace IdleTowerDefense.Engine
{
    public sealed class Game
    {
        public Time Time { get; }
        public Scene Scene { get; }
        public GameLoop Loop { get; }

        public Game()
        {
            Time = new Time();
            Scene = new Scene();
            Loop = new GameLoop(Time, Scene);
        }
    }
}
