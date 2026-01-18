namespace IdleTowerDefense.Engine
{
    public sealed class GameLoop
    {
        private readonly Time _time;
        private readonly Scene _scene;

        public GameLoop(Time time, Scene scene)
        {
            _time = time;
            _scene = scene;
        }

        public void Tick(float rawDeltaSeconds)
        {
            _time.Step(rawDeltaSeconds);
            _scene.Update(_time.DeltaSeconds);
            _scene.Render();
        }
    }
}
