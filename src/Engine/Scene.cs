using System.Collections.Generic;

namespace IdleTowerDefense.Engine
{
    public sealed class Scene
    {
        private readonly List<IUpdatable> _updateables = new List<IUpdatable>();
        private readonly List<IRenderable> _renderables = new List<IRenderable>();

        public void Add(IUpdatable updatable)
        {
            _updateables.Add(updatable);
        }

        public void Add(IRenderable renderable)
        {
            _renderables.Add(renderable);
        }

        public void Update(float dt)
        {
            for (int i = 0; i < _updateables.Count; i++)
            {
                _updateables[i].Update(dt);
            }
        }

        public void Render()
        {
            for (int i = 0; i < _renderables.Count; i++)
            {
                _renderables[i].Render();
            }
        }
    }
}
