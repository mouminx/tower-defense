using System;
using System.Collections.Generic;
using IdleTowerDefense.Engine;
using IdleTowerDefense.Game.Combat;
using IdleTowerDefense.Game.Config;
using IdleTowerDefense.Game.Core;
using IdleTowerDefense.Game.Entities;
using IdleTowerDefense.Game.Entities.Enemies;
using IdleTowerDefense.Game.Entities.Player;
using IdleTowerDefense.Game.Progression;
using IdleTowerDefense.Game.Waves;
using IdleTowerDefense.Game.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using XnaGame = Microsoft.Xna.Framework.Game;
using EngineGame = IdleTowerDefense.Engine.Game;
using EngineVector2 = IdleTowerDefense.Engine.Vector2;
using XnaVector2 = Microsoft.Xna.Framework.Vector2;

namespace IdleTowerDefense;

public class Game1 : XnaGame
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _pixel;

    private EngineGame _engine;
    private RunContext _context;
    private GameRunner _runner;
    private WaveManager _waves;

    private float _worldScale = 20.0f;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _engine = new EngineGame();
        _context = BuildRunContext();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        _engine.Loop.Tick((float)gameTime.ElapsedGameTime.TotalSeconds);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin();
        DrawTower();
        DrawEnemies();
        DrawProjectiles();
        _spriteBatch.End();

        base.Draw(gameTime);
    }

    private RunContext BuildRunContext()
    {
        var random = new RandomService();
        var eventsBus = new EventBus();
        var balance = new BalanceConfig();
        var state = new GameState();

        var player = new PlayerTower(
            new EntityId(1),
            new EngineVector2(0, 0),
            new PlayerStats(),
            new TowerTargeting(),
            new TowerWeapon());

        var world = new World(new WorldBounds(12.0f), new Path(new List<EngineVector2>()), player);
        float spawnRadius = 10.0f;
        int spawnCount = 12;
        for (int i = 0; i < spawnCount; i++)
        {
            float angle = (float)(Math.PI * 2.0 * i / spawnCount);
            var pos = new EngineVector2((float)Math.Cos(angle) * spawnRadius, (float)Math.Sin(angle) * spawnRadius);
            world.SpawnPoints.Add(new SpawnPoint(pos));
        }

        var context = new RunContext(state, balance, world, random, eventsBus);
        var factory = new EnemyFactory(new List<EnemyArchetypeConfig> { new EnemyArchetypeConfig() });
        _waves = new WaveManager(factory, new DifficultyScaler());
        var combat = new CombatResolver(new DamageCalculator(), new CritCalculator());
        var wallet = new CurrencyWallet();

        _runner = new GameRunner(context, _waves, combat, wallet);
        _engine.Scene.Add(_runner);

        _waves.StartWave(new WaveDefinition(0, 10.0f, 20, 0.6f, "minor"));

        return context;
    }

    private void DrawTower()
    {
        var tower = _context.World.PlayerTower;
        DrawRing(ToScreen(tower.Position), tower.Stats.Range * _worldScale, Color.DodgerBlue);
        DrawCircle(ToScreen(tower.Position), 10.0f, Color.SkyBlue);
    }

    private void DrawEnemies()
    {
        for (int i = 0; i < _context.World.Enemies.Count; i++)
        {
            var enemy = _context.World.Enemies[i];
            DrawCircle(ToScreen(enemy.Position), 8.0f, Color.OrangeRed);
        }
    }

    private void DrawProjectiles()
    {
        for (int i = 0; i < _context.World.Projectiles.Count; i++)
        {
            var projectile = _context.World.Projectiles[i];
            DrawCircle(ToScreen(projectile.Position), 3.0f, Color.Gold);
        }
    }

    private XnaVector2 ToScreen(EngineVector2 worldPos)
    {
        var viewport = GraphicsDevice.Viewport;
        float centerX = viewport.Width * 0.5f;
        float centerY = viewport.Height * 0.5f;
        return new XnaVector2(centerX + worldPos.X * _worldScale, centerY + worldPos.Y * _worldScale);
    }

    private void DrawCircle(XnaVector2 center, float radius, Color color)
    {
        float size = radius * 2.0f;
        var rect = new Rectangle((int)(center.X - radius), (int)(center.Y - radius), (int)size, (int)size);
        _spriteBatch.Draw(_pixel, rect, color);
    }

    private void DrawRing(XnaVector2 center, float radius, Color color)
    {
        int segments = 64;
        float step = (float)(Math.PI * 2.0 / segments);
        float thickness = 2.0f;

        for (int i = 0; i < segments; i++)
        {
            float angle = step * i;
            float x = center.X + (float)Math.Cos(angle) * radius;
            float y = center.Y + (float)Math.Sin(angle) * radius;
            var rect = new Rectangle((int)(x - thickness * 0.5f), (int)(y - thickness * 0.5f), (int)thickness, (int)thickness);
            _spriteBatch.Draw(_pixel, rect, color);
        }
    }
}
