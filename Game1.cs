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
using IdleTowerDefense.Game.UI;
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
    private RenderTarget2D _sceneTarget;
    private RenderTarget2D _bloomTargetA;
    private RenderTarget2D _bloomTargetB;
    private RenderTarget2D _bloomRawTarget;
    private RenderTarget2D _combineTarget;
    private Effect _bloomExtractEffect;
    private Effect _bloomBlurEffect;
    private Effect _bloomCombineEffect;
    private int _targetWidth;
    private int _targetHeight;
    private int _postProcessMode;

    private EngineGame _engine;
    private RunContext _context;
    private GameRunner _runner;
    private ContinuousSpawner _spawner;
    private HudView _hud;
    private List<OverclockCard> _overclockPool;
    private List<OverclockCard> _overclockChoices;
    private OverclockSlot[] _overclockSlots = new OverclockSlot[3];
    private bool _upgradeMenuActive;
    private int _hoveredOption = -1;
    private int _draggingIndex = -1;
    private OverclockCard _draggingCard;
    private XnaVector2 _dragOffset;
    private Rectangle _skipRect;
    private bool _skipHovered;
    private Rectangle _upgradeRect;
    private bool _upgradeHovered;
    private bool _upgradeSelectMode;
    private int _upgradeHoveredSlot = -1;
    private string _upgradeTooltip = string.Empty;
    private readonly List<FloatingText> _floatingTexts = new List<FloatingText>();
    private readonly List<CoinBurst> _coinBursts = new List<CoinBurst>();
    private float _upgradeCloseTimer;
    private bool _pendingUpgradeSuccessText;
    private bool _pendingUpgradeApply;
    private bool _lootUiActive;
    private LootBox _activeLootBox;
    private float _lootDecodeTimer;
    private string _lootDecodeText = string.Empty;
    private Rectangle _lootConfirmRect;
    private Rectangle _lootSkipRect;
    private bool _lootConfirmHover;
    private bool _lootSkipHover;
    private float _lootUiRotation;
    private bool _debugSpeed5x;
    private bool _debugDamage30x;
    private readonly Random _uiRandom = new Random();
    private MouseState _previousMouse;
    private KeyboardState _previousKeyboard;
    private bool _showStatsPanel;
    private bool _pauseMenuActive;
    private int _pauseHovered = -1;
    private Rectangle _pauseConfirmYesRect;
    private Rectangle _pauseConfirmNoRect;
    private bool _pauseConfirmYesHover;
    private bool _pauseConfirmNoHover;
    private bool _confirmRestart;
    private bool _confirmQuit;
    private int _windowedWidth = 1280;
    private int _windowedHeight = 720;
    private bool _isWindowed;
    private readonly List<LootPulse> _lootPulses = new List<LootPulse>();
    private float _uiPulseSeconds;
    private bool _lootTierBurstSpawned;
    private readonly List<RingBurst> _ringBursts = new List<RingBurst>();

    private const float RenderScale = 1.3f;
    private float _worldScale = 20.0f * RenderScale;

    private static readonly Dictionary<char, string[]> Font = new Dictionary<char, string[]>
    {
        ['0'] = new[] { "01110", "10001", "10011", "10101", "11001", "10001", "01110" },
        ['1'] = new[] { "00100", "01100", "00100", "00100", "00100", "00100", "01110" },
        ['2'] = new[] { "01110", "10001", "00001", "00010", "00100", "01000", "11111" },
        ['3'] = new[] { "11110", "00001", "00001", "01110", "00001", "00001", "11110" },
        ['4'] = new[] { "00010", "00110", "01010", "10010", "11111", "00010", "00010" },
        ['5'] = new[] { "11111", "10000", "11110", "00001", "00001", "10001", "01110" },
        ['6'] = new[] { "00110", "01000", "10000", "11110", "10001", "10001", "01110" },
        ['7'] = new[] { "11111", "00001", "00010", "00100", "01000", "01000", "01000" },
        ['8'] = new[] { "01110", "10001", "10001", "01110", "10001", "10001", "01110" },
        ['9'] = new[] { "01110", "10001", "10001", "01111", "00001", "00010", "11100" },
        ['A'] = new[] { "01110", "10001", "10001", "11111", "10001", "10001", "10001" },
        ['B'] = new[] { "11110", "10001", "10001", "11110", "10001", "10001", "11110" },
        ['C'] = new[] { "01111", "10000", "10000", "10000", "10000", "10000", "01111" },
        ['D'] = new[] { "11110", "10001", "10001", "10001", "10001", "10001", "11110" },
        ['E'] = new[] { "11111", "10000", "10000", "11110", "10000", "10000", "11111" },
        ['F'] = new[] { "11111", "10000", "10000", "11110", "10000", "10000", "10000" },
        ['G'] = new[] { "01110", "10001", "10000", "10111", "10001", "10001", "01110" },
        ['H'] = new[] { "10001", "10001", "10001", "11111", "10001", "10001", "10001" },
        ['I'] = new[] { "01110", "00100", "00100", "00100", "00100", "00100", "01110" },
        ['K'] = new[] { "10001", "10010", "10100", "11000", "10100", "10010", "10001" },
        ['L'] = new[] { "10000", "10000", "10000", "10000", "10000", "10000", "11111" },
        ['M'] = new[] { "10001", "11011", "10101", "10001", "10001", "10001", "10001" },
        ['N'] = new[] { "10001", "11001", "10101", "10011", "10001", "10001", "10001" },
        ['O'] = new[] { "01110", "10001", "10001", "10001", "10001", "10001", "01110" },
        ['P'] = new[] { "11110", "10001", "10001", "11110", "10000", "10000", "10000" },
        ['R'] = new[] { "11110", "10001", "10001", "11110", "10100", "10010", "10001" },
        ['S'] = new[] { "01111", "10000", "10000", "01110", "00001", "00001", "11110" },
        ['T'] = new[] { "11111", "00100", "00100", "00100", "00100", "00100", "00100" },
        ['U'] = new[] { "10001", "10001", "10001", "10001", "10001", "10001", "01110" },
        ['V'] = new[] { "10001", "10001", "10001", "10001", "10001", "01010", "00100" },
        ['W'] = new[] { "10001", "10001", "10001", "10101", "10101", "10101", "01010" },
        ['Y'] = new[] { "10001", "10001", "01010", "00100", "00100", "00100", "00100" },
        ['X'] = new[] { "10001", "10001", "01010", "00100", "01010", "10001", "10001" },
        ['Z'] = new[] { "11111", "00001", "00010", "00100", "01000", "10000", "11111" },
        ['.'] = new[] { "00000", "00000", "00000", "00000", "00000", "00110", "00110" },
        ['%'] = new[] { "11001", "11010", "00100", "01000", "10110", "00110", "00000" },
        ['/'] = new[] { "00001", "00010", "00100", "01000", "10000", "00000", "00000" },
        ['$'] = new[] { "00100", "01111", "10100", "01110", "00101", "11110", "00100" },
        ['-'] = new[] { "00000", "00000", "00000", "11111", "00000", "00000", "00000" },
        [':'] = new[] { "00000", "00100", "00100", "00000", "00100", "00100", "00000" },
        [' '] = new[] { "00000", "00000", "00000", "00000", "00000", "00000", "00000" }
    };

    private enum OverclockCategory
    {
        Shield,
        Tempo,
        Stability
    }

    private sealed class LootPulse
    {
        public EngineVector2 Position;
        public float AgeSeconds;
        public float LifetimeSeconds;
        public Color Color;
        public int Seed;
    }

    private sealed class RingBurst
    {
        public EngineVector2 Position;
        public float AgeSeconds;
        public float LifetimeSeconds;
        public Color Color;
    }

    private sealed class OverclockCard
    {
        public string Id { get; }
        public string Title { get; }
        public string Description { get; }
        public OverclockCategory Category { get; }
        public Color Color { get; }
        public Action<PlayerStats> Apply { get; }
        public Action<PlayerStats> Remove { get; }
        public Rectangle Rect { get; set; }

        public OverclockCard(string id, string title, string description, OverclockCategory category, Color color, Action<PlayerStats> apply, Action<PlayerStats> remove)
        {
            Id = id;
            Title = title;
            Description = description;
            Category = category;
            Color = color;
            Apply = apply;
            Remove = remove;
        }
    }

    private sealed class OverclockSlot
    {
        public OverclockCard Card { get; set; }
        public Rectangle Rect { get; set; }
        public int Level { get; set; }
    }

    private sealed class FloatingText
    {
        public XnaVector2 Position;
        public float AgeSeconds;
        public float DurationSeconds;
        public float HoldSeconds;
        public string Text;
        public Color Color;
        public float ScaleMultiplier;
    }

    private sealed class CoinBurst
    {
        public XnaVector2 Position;
        public XnaVector2 Velocity;
        public float AgeSeconds;
        public float DurationSeconds;
        public float Size;
    }

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.AllowUserResizing = true;
    }

    protected override void Initialize()
    {
        _engine = new EngineGame();
        _context = BuildRunContext();
        _overclockPool = BuildOverclockPool();
        _overclockChoices = new List<OverclockCard>();
        for (int i = 0; i < _overclockSlots.Length; i++)
        {
            _overclockSlots[i] = new OverclockSlot();
        }
        _hud = new HudView();
        ApplyWindowed(false);
        _graphics.ApplyChanges();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
        _bloomExtractEffect = Content.Load<Effect>("Shaders/BloomExtract");
        _bloomBlurEffect = Content.Load<Effect>("Shaders/BloomBlur");
        _bloomCombineEffect = Content.Load<Effect>("Shaders/BloomCombine");
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed)
            Exit();

        var keyboard = Keyboard.GetState();
        if (keyboard.IsKeyDown(Keys.Escape) && !_previousKeyboard.IsKeyDown(Keys.Escape))
        {
            _pauseMenuActive = !_pauseMenuActive;
            _pauseHovered = -1;
            _confirmRestart = false;
            _confirmQuit = false;
        }

        if (keyboard.IsKeyDown(Keys.Tab) && !_previousKeyboard.IsKeyDown(Keys.Tab))
        {
            _showStatsPanel = !_showStatsPanel;
        }

        if (keyboard.IsKeyDown(Keys.F1) && !_previousKeyboard.IsKeyDown(Keys.F1))
        {
            _postProcessMode = (_postProcessMode + 1) % 3;
        }

        if (keyboard.IsKeyDown(Keys.F2) && !_previousKeyboard.IsKeyDown(Keys.F2))
        {
            _debugSpeed5x = !_debugSpeed5x;
        }

        if (keyboard.IsKeyDown(Keys.F3) && !_previousKeyboard.IsKeyDown(Keys.F3))
        {
            _debugDamage30x = !_debugDamage30x;
        }

        var dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _uiPulseSeconds += dt;
        float debugSpeed = _debugSpeed5x ? 5.0f : 1.0f;
        _engine.Time.SetTimeScale(_context.World.PlayerTower.Stats.TimeScaleMultiplier * debugSpeed);
        _runner.SetMoneyTargetWorld(ToWorld(_hud.GetMoneyAnchor(GraphicsDevice, _context)));
        _runner.DebugDamageMultiplier = _debugDamage30x ? 30.0f : 1.0f;
        _hud.Update(dt, _runner.ConsumeMoneyFlash(), _runner.ConsumeHealthFlash(), _context);
        UpdateLootPulses(dt);
        UpdateFloatingTexts(dt);
        UpdateCoinBursts(dt);

        if (_pauseMenuActive)
        {
            UpdatePauseMenuInput();
            _previousMouse = Mouse.GetState();
            _previousKeyboard = keyboard;
            base.Update(gameTime);
            return;
        }

        if (_lootUiActive)
        {
            UpdateLootUiInput(dt);
            if (_activeLootBox != null && !_lootTierBurstSpawned && _lootDecodeTimer >= 3.0f)
            {
                SpawnRingBurst(GetTierColor(_activeLootBox.Tier));
                _lootTierBurstSpawned = true;
            }

            UpdateRingBursts(dt);
            _previousMouse = Mouse.GetState();
            _previousKeyboard = keyboard;
            base.Update(gameTime);
            return;
        }
        if (_runner.IsPaused)
        {
            if (!_upgradeMenuActive)
            {
                OpenUpgradeMenu();
            }
            if (_upgradeCloseTimer > 0.0f)
            {
                _upgradeCloseTimer -= dt;
                if (_upgradeCloseTimer <= 0.0f)
                {
                    _upgradeMenuActive = false;
                    _upgradeSelectMode = false;
                    _draggingCard = null;
                    _draggingIndex = -1;
                    if (_pendingUpgradeSuccessText)
                    {
                        var viewport = GraphicsDevice.Viewport;
                        SpawnFloatingText(
                            "OVERCLOCK UPGRADE PURCHASED",
                            new XnaVector2(viewport.Width * 0.5f, viewport.Height * 0.5f - 120),
                            Color.LightGreen,
                            2.0f,
                            2.2f,
                            1.0f);
                        _pendingUpgradeSuccessText = false;
                    }
                    if (_pendingUpgradeApply)
                    {
                        _runner.ApplyUpgrade(_ => { });
                        _pendingUpgradeApply = false;
                    }
                }
            }
            else
            {
                UpdateUpgradeMenuInput();
            }
        }
        else
        {
            if (_upgradeMenuActive)
            {
                _upgradeMenuActive = false;
                _upgradeSelectMode = false;
                _hoveredOption = -1;
                _draggingCard = null;
                _draggingIndex = -1;
            }

            TryOpenLootBox();
            _engine.Loop.Tick(dt);
        }

        UpdateRingBursts(dt);

        _previousMouse = Mouse.GetState();
        _previousKeyboard = keyboard;

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        EnsureRenderTargets();
        GraphicsDevice.SetRenderTarget(_sceneTarget);
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin();
        DrawBackgroundGrid();
        DrawTower();
        DrawEnemies();
        DrawLootPulses();
        DrawRingBursts();
        DrawLootBoxes();
        DrawProjectiles();
        DrawXpOrbs();
        DrawMoneyOrbs();
        DrawSparkles();
        DrawDeathParticles();
        DrawCritPopups();
        DrawHud();
        DrawDebugToggles();
        if (!_pauseMenuActive && !_upgradeMenuActive)
        {
            DrawOverclockSidebarSlots();
        }
        if (_pauseMenuActive)
        {
            DrawPauseMenu();
        }
        if (!_pauseMenuActive)
        {
            if (_runner.IsPaused)
            {
                DrawUpgradeMenu();
            }
            if (_lootUiActive)
            {
                DrawLootUi();
            }
        }
        DrawCoinBursts();
        DrawFloatingTexts();
        _spriteBatch.End();

        ApplyBloom();

        switch (_postProcessMode)
        {
            case 1:
                PresentTarget(_bloomRawTarget);
                break;
            case 2:
                PresentTarget(_combineTarget);
                break;
            default:
                PresentTarget(_sceneTarget);
                break;
        }

        base.Draw(gameTime);
    }

    private void PresentTarget(RenderTarget2D target)
    {
        var viewport = GraphicsDevice.Viewport;
        var fullRect = new Rectangle(0, 0, viewport.Width, viewport.Height);
        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin();
        _spriteBatch.Draw(target, fullRect, Color.White);
        _spriteBatch.End();
    }

    private void EnsureRenderTargets()
    {
        var viewport = GraphicsDevice.Viewport;
        if (_sceneTarget != null && _targetWidth == viewport.Width && _targetHeight == viewport.Height)
        {
            return;
        }

        _targetWidth = viewport.Width;
        _targetHeight = viewport.Height;

        _sceneTarget?.Dispose();
        _bloomTargetA?.Dispose();
        _bloomTargetB?.Dispose();
        _bloomRawTarget?.Dispose();
        _combineTarget?.Dispose();

        _sceneTarget = new RenderTarget2D(GraphicsDevice, _targetWidth, _targetHeight, false, SurfaceFormat.Color, DepthFormat.None);
        _bloomTargetA = new RenderTarget2D(GraphicsDevice, _targetWidth, _targetHeight, false, SurfaceFormat.Color, DepthFormat.None);
        _bloomTargetB = new RenderTarget2D(GraphicsDevice, _targetWidth, _targetHeight, false, SurfaceFormat.Color, DepthFormat.None);
        _bloomRawTarget = new RenderTarget2D(GraphicsDevice, _targetWidth, _targetHeight, false, SurfaceFormat.Color, DepthFormat.None);
        _combineTarget = new RenderTarget2D(GraphicsDevice, _targetWidth, _targetHeight, false, SurfaceFormat.Color, DepthFormat.None);
    }

    private void ApplyBloom()
    {
        var viewport = GraphicsDevice.Viewport;
        var fullRect = new Rectangle(0, 0, viewport.Width, viewport.Height);

        GraphicsDevice.SetRenderTarget(_bloomRawTarget);
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin(blendState: BlendState.Additive);
        bool drewBloom = DrawBloomEmitters();
        if (!drewBloom)
        {
            _spriteBatch.Draw(_pixel, new Rectangle(8, 8, 12, 12), Color.White);
        }
        _spriteBatch.End();

        GraphicsDevice.SetRenderTarget(_bloomTargetB);
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin(blendState: BlendState.Additive, samplerState: SamplerState.LinearClamp);
        _spriteBatch.Draw(_bloomRawTarget, fullRect, Color.White * 0.25f);
        DrawBloomOffsets(fullRect, 2, 0.12f);
        DrawBloomOffsets(fullRect, 4, 0.07f);
        _spriteBatch.End();

        GraphicsDevice.SetRenderTarget(_combineTarget);
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin(blendState: BlendState.Opaque, samplerState: SamplerState.LinearClamp);
        _spriteBatch.Draw(_sceneTarget, fullRect, Color.White);
        _spriteBatch.End();
        _spriteBatch.Begin(blendState: BlendState.Additive, samplerState: SamplerState.LinearClamp);
        _spriteBatch.Draw(_bloomTargetB, fullRect, Color.White * 0.7f);
        _spriteBatch.End();
    }

    private void DrawBloomOffsets(Rectangle fullRect, int radius, float alpha)
    {
        for (int y = -radius; y <= radius; y++)
        {
            for (int x = -radius; x <= radius; x++)
            {
                if (x == 0 && y == 0)
                {
                    continue;
                }

                int offsetX = x * 2;
                int offsetY = y * 2;
                var rect = new Rectangle(fullRect.X + offsetX, fullRect.Y + offsetY, fullRect.Width, fullRect.Height);
                _spriteBatch.Draw(_bloomRawTarget, rect, Color.White * alpha);
            }
        }
    }

    private bool DrawBloomEmitters()
    {
        // Emissive-only pass for bloom.
        bool drew = false;
        var towerPos = ToScreen(_context.World.PlayerTower.Position);
        DrawSquare(towerPos, 12.0f * RenderScale, new Color(120, 200, 255));
        drew = true;

        for (int i = 0; i < _context.World.Projectiles.Count; i++)
        {
            var projectile = _context.World.Projectiles[i];
            var color = projectile.IsCannon ? new Color(255, 140, 60) : new Color(120, 220, 255);
            float size = (projectile.IsCannon ? 6.0f : 5.0f) * RenderScale;
            DrawSquare(ToScreen(projectile.Position), size, color);
            drew = true;
        }

        for (int i = 0; i < _runner.XPOrbs.Count; i++)
        {
            var orb = _runner.XPOrbs[i];
            DrawCircleFilled(ToScreen(orb.Position), 4.5f * RenderScale, new Color(140, 180, 255));
            drew = true;
        }

        for (int i = 0; i < _runner.MoneyOrbs.Count; i++)
        {
            var orb = _runner.MoneyOrbs[i];
            DrawCircleFilled(ToScreen(orb.Position), 4.5f * RenderScale, new Color(255, 220, 120));
            drew = true;
        }

        for (int i = 0; i < _runner.LootBoxes.Count; i++)
        {
            var box = _runner.LootBoxes[i];
            Color tierColor = GetTierColor(box.Tier);
            var screenPos = ToScreen(box.Position);
            DrawHexagon(screenPos, 14.0f * RenderScale, box.PulseSeconds * 0.6f, tierColor, (int)Math.Max(1.0f, 3.0f * RenderScale));
            drew = true;
        }

        for (int i = 0; i < _context.World.Enemies.Count; i++)
        {
            var enemy = _context.World.Enemies[i];
            Color glow = enemy.ArchetypeId == "runner"
                ? new Color(255, 220, 80)
                : enemy.ArchetypeId == "ranged"
                    ? new Color(180, 120, 255)
                    : new Color(255, 120, 80);
            var pos = ToScreen(enemy.Position);
            if (enemy.ArchetypeId == "runner")
            {
                DrawSquare(pos, 9.0f * RenderScale, glow);
            }
            else if (enemy.ArchetypeId == "ranged")
            {
                DrawTriangle(pos, 11.0f * RenderScale, glow);
            }
            else
            {
                DrawSquare(pos, 9.0f * RenderScale, glow);
            }
            drew = true;
        }

        if (_lootUiActive && _activeLootBox != null && _lootDecodeTimer >= 3.7f)
        {
            var viewport = GraphicsDevice.Viewport;
            int width = 560;
            int height = 280;
            int x = (viewport.Width - width) / 2;
            int y = (viewport.Height - height) / 2;
            var rect = new Rectangle(x, y, width, height);
            var center = new XnaVector2(rect.Center.X, rect.Center.Y);
            Color tierColor = GetTierColor(_activeLootBox.Tier);
            var bright = new Color(
                (byte)Math.Min(255, tierColor.R + 80),
                (byte)Math.Min(255, tierColor.G + 80),
                (byte)Math.Min(255, tierColor.B + 80),
                (byte)220);
            float grow = GetLootUiEffectGrow();
            DrawLootUiRays(center, _lootUiRotation, bright, 1.8f, grow);
            DrawLootUiOrbitParticles(center, _lootUiRotation, bright, 1.6f, grow);
            drew = true;
        }

        return drew;
    }

    private void DrawBackgroundGrid()
    {
        var viewport = GraphicsDevice.Viewport;
        int spacing = (int)(20 * RenderScale);
        Color color = new Color(60, 60, 60, 18);

        for (int x = 0; x <= viewport.Width; x += spacing)
        {
            _spriteBatch.Draw(_pixel, new Rectangle(x, 0, 1, viewport.Height), color);
        }

        for (int y = 0; y <= viewport.Height; y += spacing)
        {
            _spriteBatch.Draw(_pixel, new Rectangle(0, y, viewport.Width, 1), color);
        }
    }

    private void SpawnRingBurst(Color color)
    {
        var viewport = GraphicsDevice.Viewport;
        var center = ToWorld(new XnaVector2(viewport.Width * 0.5f, viewport.Height * 0.5f));
        for (int i = 0; i < 3; i++)
        {
            _ringBursts.Add(new RingBurst
            {
                Position = center,
                AgeSeconds = -0.08f * i,
                LifetimeSeconds = 1.1f,
                Color = color
            });
        }
    }

    private void UpdateRingBursts(float dt)
    {
        for (int i = _ringBursts.Count - 1; i >= 0; i--)
        {
            var burst = _ringBursts[i];
            burst.AgeSeconds += dt;
            if (burst.AgeSeconds > burst.LifetimeSeconds)
            {
                _ringBursts.RemoveAt(i);
            }
            else
            {
                _ringBursts[i] = burst;
            }
        }
    }

    private void DrawRingBursts()
    {
        for (int i = 0; i < _ringBursts.Count; i++)
        {
            var burst = _ringBursts[i];
            if (burst.AgeSeconds < 0.0f)
            {
                continue;
            }

            float t = Math.Clamp(burst.AgeSeconds / burst.LifetimeSeconds, 0.0f, 1.0f);
            float maxRadius = Math.Min(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height) * 0.6f;
            float radius = (20.0f + maxRadius * t);
            float fade = 1.0f - t;
            float smooth = fade * fade * (3.0f - 2.0f * fade);
            byte alpha = (byte)(220 * smooth);
            byte fadeR = (byte)(burst.Color.R * smooth);
            byte fadeG = (byte)(burst.Color.G * smooth);
            byte fadeB = (byte)(burst.Color.B * smooth);
            var color = new Color(fadeR, fadeG, fadeB, alpha);
            var center = ToScreen(burst.Position);
            DrawSolidRing(center, radius, 6.0f * RenderScale, color);
            DrawTierRays(center, radius * 0.6f, burst.Color, t, smooth);
        }
    }

    private void DrawRingBurst(XnaVector2 center, float radius, Color color)
    {
        int segments = 96;
        float step = (float)(Math.PI * 2.0 / segments);
        float thickness = 3.0f * RenderScale;

        for (int i = 0; i < segments; i++)
        {
            float angle = step * i;
            float x = center.X + (float)Math.Cos(angle) * radius;
            float y = center.Y + (float)Math.Sin(angle) * radius;
            var rect = new Rectangle((int)(x - thickness * 0.5f), (int)(y - thickness * 0.5f), (int)thickness, (int)thickness);
            _spriteBatch.Draw(_pixel, rect, color);
        }
    }

    private void DrawSolidRing(XnaVector2 center, float radius, float thickness, Color color)
    {
        float innerRadius = Math.Max(0.0f, radius - thickness);
        int outer = (int)Math.Ceiling(radius);
        for (int y = -outer; y <= outer; y++)
        {
            float ySq = y * y;
            float outerWidth = radius * radius - ySq;
            if (outerWidth <= 0.0f)
            {
                continue;
            }

            int outerHalf = (int)Math.Sqrt(outerWidth);
            float innerWidth = innerRadius * innerRadius - ySq;
            int innerHalf = innerWidth > 0.0f ? (int)Math.Sqrt(innerWidth) : 0;

            int leftOuter = (int)(center.X - outerHalf);
            int rightOuter = (int)(center.X + outerHalf);
            int leftInner = (int)(center.X - innerHalf);
            int rightInner = (int)(center.X + innerHalf);
            int drawY = (int)center.Y + y;

            if (innerHalf <= 0)
            {
                var rect = new Rectangle(leftOuter, drawY, rightOuter - leftOuter + 1, 1);
                _spriteBatch.Draw(_pixel, rect, color);
            }
            else
            {
                var leftRect = new Rectangle(leftOuter, drawY, leftInner - leftOuter + 1, 1);
                var rightRect = new Rectangle(rightInner, drawY, rightOuter - rightInner + 1, 1);
                _spriteBatch.Draw(_pixel, leftRect, color);
                _spriteBatch.Draw(_pixel, rightRect, color);
            }
        }
    }

    private void DrawTierRays(XnaVector2 center, float radius, Color baseColor, float t, float fade)
    {
        int rays = 16;
        float rotation = t * 2.2f;
        for (int i = 0; i < rays; i++)
        {
            float angle = rotation + (float)(Math.PI * 2.0 * i / rays);
            float variance = 0.7f + 0.5f * (float)Math.Sin(i * 1.7f + t * 6.0f);
            float length = radius * (1.4f + 0.6f * variance);
            byte alpha = (byte)(140 * fade);
            Color shade = GetTierShade(baseColor, 0.2f + 0.6f * variance, alpha);
            shade = new Color((byte)(shade.R * fade), (byte)(shade.G * fade), (byte)(shade.B * fade), alpha);
            var end = new XnaVector2(center.X + (float)Math.Cos(angle) * length, center.Y + (float)Math.Sin(angle) * length);
            DrawLine(center, end, (int)Math.Max(1.0f, 2.0f * RenderScale), shade);
        }
    }

    private Color GetTierShade(Color baseColor, float mix, byte alpha)
    {
        Color mixed = Color.Lerp(baseColor, Color.White, mix);
        return new Color(mixed.R, mixed.G, mixed.B, alpha);
    }

    private RunContext BuildRunContext()
    {
        var random = new RandomService();
        var eventsBus = new EventBus();
        var balance = new BalanceConfig();
        var state = new GameState();

        var stats = new PlayerStats();
        stats.CurrentHealth = stats.MaxHealth;

        var player = new PlayerTower(
            new EntityId(1),
            new EngineVector2(0, 0),
            stats,
            new TowerTargeting(),
            new TowerWeapon());

        float spawnRadius = 20.0f;
        var world = new World(new WorldBounds(spawnRadius), new Path(new List<EngineVector2>()), player);
        int spawnCount = 12;
        for (int i = 0; i < spawnCount; i++)
        {
            float angle = (float)(Math.PI * 2.0 * i / spawnCount);
            var pos = new EngineVector2((float)Math.Cos(angle) * spawnRadius, (float)Math.Sin(angle) * spawnRadius);
            world.SpawnPoints.Add(new SpawnPoint(pos));
        }

        var context = new RunContext(state, balance, world, random, eventsBus);
        var factory = new EnemyFactory(new List<EnemyArchetypeConfig>
        {
            new EnemyArchetypeConfig
            {
                Id = "minor",
                MaxHealth = 10.0f,
                Damage = 1.0f,
                MoveSpeed = 1.2f,
                Reward = 1,
                XpReward = 1,
                Behavior = "BasicChase"
            },
            new EnemyArchetypeConfig
            {
                Id = "runner",
                MaxHealth = 8.0f,
                DamageMin = 2.0f,
                DamageMax = 3.0f,
                MoveSpeed = 1.7f,
                Reward = 1,
                XpReward = 2,
                Behavior = "BasicChase"
            },
            new EnemyArchetypeConfig
            {
                Id = "ranged",
                MaxHealth = 12.0f,
                DamageMin = 1.0f,
                DamageMax = 5.0f,
                MoveSpeed = 1.5f,
                Reward = 2,
                XpReward = 4,
                Behavior = "RangedApproach",
                AttackRange = 5.5f,
                FireRate = 1.2f,
                ProjectileSpeed = 8.0f
            }
        });
        _spawner = new ContinuousSpawner(factory, new DifficultyScaler());
        var combat = new CombatResolver(new DamageCalculator(), new CritCalculator());
        var wallet = new CurrencyWallet();

        _runner = new GameRunner(context, _spawner, combat, wallet);
        _engine.Scene.Add(_runner);

        return context;
    }

    private void DrawTower()
    {
        var tower = _context.World.PlayerTower;
        DrawRing(ToScreen(tower.Position), tower.Stats.Range * _worldScale, Color.DodgerBlue);
        DrawSquare(ToScreen(tower.Position), 10.0f * RenderScale, Color.SkyBlue);
    }

    private void DrawEnemies()
    {
        for (int i = 0; i < _context.World.Enemies.Count; i++)
        {
            var enemy = _context.World.Enemies[i];
            var pos = ToScreen(enemy.Position);
            if (enemy.ArchetypeId == "runner")
            {
                DrawSquare(pos, 7.0f * RenderScale, Color.Gold);
            }
            else if (enemy.ArchetypeId == "ranged")
            {
                DrawTriangle(pos, 9.0f * RenderScale, Color.MediumPurple);
            }
            else
            {
                DrawCircle(pos, 8.0f * RenderScale, Color.OrangeRed);
            }
        }
    }

    private void DrawProjectiles()
    {
        for (int i = 0; i < _context.World.Projectiles.Count; i++)
        {
            var projectile = _context.World.Projectiles[i];
            var color = projectile.IsCannon ? new Color(230, 80, 30) : Color.Cyan;
            float size = projectile.IsCannon ? 4.0f : 3.0f;
            DrawSquare(ToScreen(projectile.Position), size * RenderScale, color);
        }

        for (int i = 0; i < _context.World.EnemyProjectiles.Count; i++)
        {
            var projectile = _context.World.EnemyProjectiles[i];
            DrawSquare(ToScreen(projectile.Position), 3.0f * RenderScale, Color.MediumPurple);
        }
    }

    private void DrawLootBoxes()
    {
        var boxes = _runner.LootBoxes;
        var mouse = Mouse.GetState();
        for (int i = 0; i < boxes.Count; i++)
        {
            var box = boxes[i];
            float pulse = 0.5f + 0.5f * (float)Math.Sin(box.PulseSeconds * 2.0f);
            Color tierColor = GetTierColor(box.Tier);
            float seed = (box.ColorSeed % 1000) * 0.01f;
            byte r = (byte)(80 + 175 * (0.5f + 0.5f * (float)Math.Sin(box.PulseSeconds * 3.4f + seed)));
            byte g = (byte)(80 + 175 * (0.5f + 0.5f * (float)Math.Sin(box.PulseSeconds * 4.1f + seed + 1.4f)));
            byte b = (byte)(80 + 175 * (0.5f + 0.5f * (float)Math.Sin(box.PulseSeconds * 3.7f + seed + 2.1f)));
            Color glow = new Color(r, g, b);
            Color color = Color.Lerp(tierColor, glow, 0.35f + 0.2f * pulse);
            float rotation = box.PulseSeconds * 0.6f;
            var screenPos = ToScreen(box.Position);
            DrawLootBurstParticles(screenPos, color, box.PulseSeconds, box.ColorSeed);
            DrawLootRays(screenPos, 16.0f * RenderScale, color, rotation, 12, 1.6f, 0.95f);
            DrawLootRays(screenPos, 16.0f * RenderScale, color, rotation * 0.6f, 18, 2.0f, 0.4f);
            DrawHexagon(screenPos, 10.0f * RenderScale, rotation, color, (int)Math.Max(1.0f, 2.0f * RenderScale));

            float dx = mouse.Position.X - screenPos.X;
            float dy = mouse.Position.Y - screenPos.Y;
            if (dx * dx + dy * dy <= 12.0f * 12.0f)
            {
                const string label = "OPEN LOOT";
                int scale = 2;
                int textWidth = label.Length * 6 * scale;
                int textHeight = 7 * scale;
                int padding = 4;
                var tagRect = new Rectangle((int)(screenPos.X - textWidth * 0.5f) - padding, (int)(screenPos.Y - 28 - textHeight) - padding, textWidth + padding * 2, textHeight + padding * 2);
                DrawPanel(tagRect, new Color(10, 10, 10), color);
                DrawText(label, new XnaVector2(tagRect.X + padding, tagRect.Y + padding), Color.White, scale);
            }
        }
    }

    private void DrawXpOrbs()
    {
        var orbs = _runner.XPOrbs;
        Color[] palette =
        {
            new Color(120, 170, 255),
            new Color(160, 120, 255),
            new Color(90, 210, 255),
            new Color(180, 100, 220)
        };

        for (int i = 0; i < orbs.Count; i++)
        {
            var orb = orbs[i];
            var color = palette[orb.ColorIndex % palette.Length];
            DrawCircleFilled(ToScreen(orb.Position), 3.0f * RenderScale, color);
        }
    }

    private void DrawMoneyOrbs()
    {
        var orbs = _runner.MoneyOrbs;
        for (int i = 0; i < orbs.Count; i++)
        {
            var orb = orbs[i];
            float dist = (float)Math.Sqrt((_runner.MoneyTargetWorld - orb.Position).LengthSquared());
            float t = Math.Clamp(1.0f - dist / 12.0f, 0.0f, 1.0f);
            float scale = 1.0f + 2.0f * t;
            DrawCircleFilled(ToScreen(orb.Position), 3.0f * RenderScale * scale, Color.Gold);
        }
    }

    private void DrawSparkles()
    {
        var sparkles = _runner.Sparkles;
        for (int i = 0; i < sparkles.Count; i++)
        {
            var sparkle = sparkles[i];
            float t = sparkle.AgeSeconds / sparkle.LifetimeSeconds;
            float size = Math.Max(1.0f, 8.0f * (1.0f - t)) * RenderScale;
            DrawStar(ToScreen(sparkle.Position), size, Color.White);
        }
    }

    private void DrawDeathParticles()
    {
        var particles = _runner.DeathParticles;
        for (int i = 0; i < particles.Count; i++)
        {
            var particle = particles[i];
            float t = particle.AgeSeconds / particle.LifetimeSeconds;
            float size = Math.Max(1.0f, 3.0f * (1.0f - t)) * RenderScale;
            DrawCircleFilled(ToScreen(particle.Position), size, Color.White);
        }
    }

    private void DrawCritPopups()
    {
        var popups = _runner.CritPopups;
        for (int i = 0; i < popups.Count; i++)
        {
            var popup = popups[i];
            float t = Math.Clamp(popup.AgeSeconds / popup.DurationSeconds, 0.0f, 1.0f);
            float ease = 1.0f - t;
            float scale = Math.Max(0.1f, 2.4f * ease * ease);
            byte alpha = (byte)(255 * ease);
            var color = new Color((byte)255, (byte)255, (byte)0, alpha);

            var screenPos = ToScreen(popup.Position);
            const string text = "CRIT!";
            float textWidth = 6.0f * scale * text.Length;
            float rise = 10.0f * t;
            var textPos = new XnaVector2(screenPos.X - textWidth * 0.5f, screenPos.Y - 22.0f - rise);
            DrawTextScaled(text, textPos, color, scale);
        }
    }

    private void DrawLootUi()
    {
        LayoutLootUi(true);
    }

    private void DrawHud()
    {
        _hud.Draw(GraphicsDevice, _spriteBatch, _pixel, _context, _showStatsPanel);
    }

    private void DrawPauseMenu()
    {
        LayoutPauseMenu(true);
    }

    private void DrawUpgradeMenu()
    {
        LayoutUpgradeMenu(true);
    }

    private void OpenUpgradeMenu()
    {
        _upgradeMenuActive = true;
        _upgradeSelectMode = false;
        _upgradeCloseTimer = 0.0f;
        _pendingUpgradeApply = false;
        _pendingUpgradeSuccessText = false;
        _overclockChoices.Clear();
        var pool = new List<OverclockCard>(_overclockPool);
        int count = Math.Min(3, pool.Count);
        for (int i = 0; i < count; i++)
        {
            int index = _uiRandom.Next(pool.Count);
            _overclockChoices.Add(pool[index]);
            pool.RemoveAt(index);
        }

        _hoveredOption = -1;
        _draggingIndex = -1;
        _draggingCard = null;
    }

    private void UpdateUpgradeMenuInput()
    {
        LayoutUpgradeMenu(false);

        var mouse = Mouse.GetState();
        _hoveredOption = -1;
        _skipHovered = _skipRect.Contains(mouse.Position);
        _upgradeHovered = _upgradeRect.Contains(mouse.Position);
        _upgradeHoveredSlot = -1;
        _upgradeTooltip = string.Empty;

        for (int i = 0; i < _overclockChoices.Count; i++)
        {
            if (_overclockChoices[i].Rect.Contains(mouse.Position))
            {
                _hoveredOption = i;
                break;
            }
        }

        bool mouseDown = mouse.LeftButton == ButtonState.Pressed && _previousMouse.LeftButton == ButtonState.Released;
        bool mouseUp = mouse.LeftButton == ButtonState.Released && _previousMouse.LeftButton == ButtonState.Pressed;

        if (_upgradeSelectMode)
        {
            if (mouse.RightButton == ButtonState.Pressed && _previousMouse.RightButton == ButtonState.Released)
            {
                _upgradeSelectMode = false;
                return;
            }

            for (int i = 0; i < _overclockSlots.Length; i++)
            {
                if (_overclockSlots[i].Rect.Contains(mouse.Position))
                {
                    _upgradeHoveredSlot = i;
                    break;
                }
            }

            if (_upgradeHoveredSlot != -1)
            {
                var slot = _overclockSlots[_upgradeHoveredSlot];
                if (slot.Card == null)
                {
                    _upgradeTooltip = "EMPTY SLOT";
                }
                else if (slot.Level >= 5)
                {
                    _upgradeTooltip = "MAXED";
                }
                else
                {
                    int cost = GetOverclockUpgradeCost(slot.Level);
                    _upgradeTooltip = $"UPGRADE $ {cost}";
                }
            }

            if (mouseDown)
            {
                if (_upgradeHoveredSlot != -1)
                {
                    var slot = _overclockSlots[_upgradeHoveredSlot];
                    if (slot.Card != null && slot.Level < 5)
                    {
                        int cost = GetOverclockUpgradeCost(slot.Level);
                        if (_runner.TrySpendCurrency(cost))
                        {
                            slot.Level += 1;
                            SpawnCoinBurst(new XnaVector2(mouse.Position.X, mouse.Position.Y));
                            _upgradeCloseTimer = 0.35f;
                            _pendingUpgradeSuccessText = true;
                            _pendingUpgradeApply = true;
                            _upgradeSelectMode = false;
                            _draggingCard = null;
                            _draggingIndex = -1;
                            return;
                        }

                        SpawnFloatingText("NOT ENOUGH $$$", new XnaVector2(mouse.Position.X, mouse.Position.Y), Color.Red, 1.2f, 1.4f, 0.7f);
                    }
                }

                if (_upgradeHovered)
                {
                    _upgradeSelectMode = false;
                }
                else if (_upgradeHoveredSlot == -1)
                {
                    _upgradeSelectMode = false;
                }
            }

            return;
        }

        if (mouseDown)
        {
            if (_hoveredOption != -1)
            {
                _draggingIndex = _hoveredOption;
                _draggingCard = _overclockChoices[_hoveredOption];
                _dragOffset = new XnaVector2(mouse.Position.X - _draggingCard.Rect.X, mouse.Position.Y - _draggingCard.Rect.Y);
            }
            else if (_skipHovered)
            {
                _runner.ApplyUpgrade(_ => { });
                _upgradeMenuActive = false;
                _upgradeSelectMode = false;
                _draggingCard = null;
                _draggingIndex = -1;
            }
            else if (_upgradeHovered)
            {
                _upgradeSelectMode = true;
            }
        }

        if (mouseUp && _draggingCard != null)
        {
            for (int i = 0; i < _overclockSlots.Length; i++)
            {
                if (_overclockSlots[i].Rect.Contains(mouse.Position))
                {
                    var stats = _context.World.PlayerTower.Stats;
                    if (_overclockSlots[i].Card != null)
                    {
                        _overclockSlots[i].Card.Remove(stats);
                    }
                    _overclockSlots[i].Card = _draggingCard;
                    _runner.ApplyUpgrade(_draggingCard.Apply);
                    _upgradeMenuActive = false;
                    _upgradeSelectMode = false;
                    break;
                }
            }

            _draggingCard = null;
            _draggingIndex = -1;
        }
    }

    private void TryOpenLootBox()
    {
        var mouse = Mouse.GetState();
        bool click = mouse.LeftButton == ButtonState.Pressed && _previousMouse.LeftButton == ButtonState.Released;
        if (!click)
        {
            return;
        }

        var boxes = _runner.LootBoxes;
        for (int i = 0; i < boxes.Count; i++)
        {
            var lootBox = boxes[i];
            var screenPos = ToScreen(lootBox.Position);
            float dx = mouse.Position.X - screenPos.X;
            float dy = mouse.Position.Y - screenPos.Y;
            if (dx * dx + dy * dy <= 12.0f * 12.0f)
            {
                _activeLootBox = lootBox;
                _lootUiActive = true;
                _lootDecodeTimer = 0.0f;
                _lootDecodeText = RandomDecodeString(18);
                _lootUiRotation = 0.0f;
                _lootTierBurstSpawned = false;
                _runner.RemoveLootBox(lootBox);
                _lootConfirmHover = false;
                _lootSkipHover = false;
                break;
            }
        }
    }

    private void UpdateLootUiInput(float dt)
    {
        if (_activeLootBox == null)
        {
            _lootUiActive = false;
            return;
        }

        float slowT = Math.Clamp(_lootDecodeTimer / 5.0f, 0.0f, 1.0f);
        float rotationSpeed = MathHelper.Lerp(2.6f, 0.35f, slowT);
        _lootUiRotation += rotationSpeed * dt;

        _lootDecodeTimer += dt;
        if (_lootDecodeTimer < 3.0f)
        {
            _lootDecodeText = RandomDecodeString(18);
        }
        else
        {
            _lootDecodeText = _activeLootBox.Name;
        }

        LayoutLootUi(false);

        var mouse = Mouse.GetState();
        _lootConfirmHover = _lootConfirmRect.Contains(mouse.Position);
        _lootSkipHover = _lootSkipRect.Contains(mouse.Position);

        if (_lootDecodeTimer < 3.5f)
        {
            return;
        }

        bool click = mouse.LeftButton == ButtonState.Pressed && _previousMouse.LeftButton == ButtonState.Released;
        if (!click)
        {
            return;
        }

        if (_lootConfirmHover)
        {
            ApplyLoot(_activeLootBox);
            CloseLootUi();
        }
        else if (_lootSkipHover)
        {
            CloseLootUi();
        }
    }

    private void LayoutUpgradeMenu(bool draw)
    {
        var viewport = GraphicsDevice.Viewport;
        int width = 560;
        int height = 320;
        int x = (viewport.Width - width) / 2;
        int y = (viewport.Height - height) / 2;
        var rect = new Rectangle(x, y, width, height);
        var titleRect = new Rectangle(rect.X, rect.Y - 52, rect.Width, 36);
        int slotSpacing = 12;
        int slotSize = GetOverclockSlotSize(rect.Width, slotSpacing);
        int slotY = titleRect.Y - slotSize - 12;

        if (draw)
        {
            float pulse = 0.5f + 0.5f * (float)Math.Sin(_uiPulseSeconds * 4.0f);
            Color baseColor = Color.MediumPurple;
            Color border = Color.Lerp(baseColor, Color.White, 0.2f + 0.4f * pulse);
            Color fill = Color.Lerp(new Color(12, 6, 20), baseColor, 0.15f + 0.15f * pulse);
            DrawPanel(titleRect, fill, border);
            DrawText("LEVEL UP", new XnaVector2(titleRect.X + 18, titleRect.Y + 8), Color.White, 2);
            DrawPanel(rect, new Color(10, 10, 10), Color.White);
        }

        int cursorX = rect.X + 16;
        int cursorY = rect.Y + 16;
        if (draw)
        {
            DrawText("DRAG AN OVERCLOCK INTO A SLOT:", new XnaVector2(cursorX, cursorY), Color.White, 2);
        }

        cursorY += 38;
        LayoutOverclocks(cursorX, cursorY, rect.Width - 32, draw);

        _skipRect = new Rectangle(rect.X + 16, rect.Bottom - 40, 120, 28);
        _upgradeRect = new Rectangle(rect.Right - 136, rect.Bottom - 40, 120, 28);
        if (draw)
        {
            Color skipColor = _skipHovered ? new Color(60, 40, 40) : new Color(40, 30, 30);
            DrawPanel(_skipRect, skipColor, Color.White);
            DrawText("SKIP", new XnaVector2(_skipRect.X + 26, _skipRect.Y + 6), Color.White, 2);
            Color upgradeColor = _upgradeHovered ? new Color(30, 60, 90) : new Color(20, 40, 60);
            DrawPanel(_upgradeRect, upgradeColor, Color.White);
            DrawText("UPGRADE", new XnaVector2(_upgradeRect.X + 10, _upgradeRect.Y + 6), Color.White, 2);
        }

        for (int i = 0; i < _overclockSlots.Length; i++)
        {
            int slotX = rect.X + 16 + i * (slotSize + slotSpacing);
            var slotRect = new Rectangle(slotX, slotY, slotSize, slotSize);
            _overclockSlots[i].Rect = slotRect;
            if (draw)
            {
                DrawPanel(slotRect, new Color(18, 18, 18), Color.White);
                var card = _overclockSlots[i].Card;
                if (card != null)
                {
                    DrawText(card.Title, new XnaVector2(slotRect.X + 6, slotRect.Y + 8), card.Color, 2);
                }
                else
                {
                    DrawText("SLOT", new XnaVector2(slotRect.X + 6, slotRect.Y + 8), Color.Gray, 2);
                }
                DrawOverclockUpgradeDots(slotRect, _overclockSlots[i]);
            }
        }

        int sideX = 16;
        int sideY = 160;
        for (int i = 0; i < _overclockSlots.Length; i++)
        {
            var slotRect = new Rectangle(sideX, sideY + i * (slotSize + slotSpacing), slotSize, slotSize);
            if (draw)
            {
                DrawPanel(slotRect, new Color(18, 18, 18), Color.White);
                var card = _overclockSlots[i].Card;
                if (card != null)
                {
                    DrawText(card.Title, new XnaVector2(slotRect.X + 6, slotRect.Y + 8), card.Color, 2);
                }
                else
                {
                    DrawText("SLOT", new XnaVector2(slotRect.X + 6, slotRect.Y + 8), Color.Gray, 2);
                }
                DrawOverclockUpgradeDots(slotRect, _overclockSlots[i]);
            }
        }

        if (draw && _upgradeSelectMode)
        {
            var overlay = new Rectangle(rect.X + 8, rect.Y + 8, rect.Width - 16, rect.Height - 16);
            DrawPanel(overlay, new Color(0, 0, 0, 140), Color.Transparent);
        }

        if (draw && _draggingCard != null)
        {
            var mouse = Mouse.GetState();
            var dragRect = new Rectangle(mouse.Position.X - (int)_dragOffset.X, mouse.Position.Y - (int)_dragOffset.Y, _draggingCard.Rect.Width, _draggingCard.Rect.Height);
            DrawOverclockCard(_draggingCard, dragRect, true);
        }

        if (draw && _upgradeSelectMode && !string.IsNullOrEmpty(_upgradeTooltip))
        {
            var mouse = Mouse.GetState();
            int scale = 2;
            int textWidth = _upgradeTooltip.Length * 6 * scale;
            int textHeight = 7 * scale;
            int padding = 4;
            var tipRect = new Rectangle(mouse.Position.X + 14, mouse.Position.Y + 12, textWidth + padding * 2, textHeight + padding * 2);
            DrawPanel(tipRect, new Color(10, 10, 10), Color.White);
            DrawText(_upgradeTooltip, new XnaVector2(tipRect.X + padding, tipRect.Y + padding), Color.White, scale);
        }
    }

    private void LayoutLootUi(bool draw)
    {
        if (_activeLootBox == null)
        {
            return;
        }

        var viewport = GraphicsDevice.Viewport;
        int width = 560;
        int height = 280;
        int x = (viewport.Width - width) / 2;
        int y = (viewport.Height - height) / 2;
        var rect = new Rectangle(x, y, width, height);

        bool revealTier = _lootDecodeTimer >= 3.0f;
        bool revealDetails = _lootDecodeTimer >= 3.5f;
        bool revealEffects = _lootDecodeTimer >= 3.7f;
        string tierLabel = GetTierLabel(_activeLootBox.Tier);

        float pulse = 0.5f + 0.5f * (float)Math.Sin(_lootDecodeTimer * 4.0f);
        Color tierColor = GetTierColor(_activeLootBox.Tier);
        Color multicolor = new Color(
            (byte)(90 + 140 * (0.5f + 0.5f * (float)Math.Sin(_lootDecodeTimer * 2.7f))),
            (byte)(90 + 140 * (0.5f + 0.5f * (float)Math.Sin(_lootDecodeTimer * 3.1f + 1.4f))),
            (byte)(90 + 140 * (0.5f + 0.5f * (float)Math.Sin(_lootDecodeTimer * 2.2f + 2.1f))));
        Color borderColor = revealTier
            ? Color.Lerp(tierColor, Color.White, 0.3f + 0.3f * pulse)
            : Color.Lerp(multicolor, Color.White, 0.2f + 0.3f * pulse);

        if (draw)
        {
            var center = new XnaVector2(rect.Center.X, rect.Center.Y);
            if (revealEffects)
            {
                float grow = GetLootUiEffectGrow();
                DrawLootUiRays(center, _lootUiRotation, borderColor, 1.0f, grow);
                var darkRayColor = new Color(
                    (byte)(borderColor.R * 0.35f),
                    (byte)(borderColor.G * 0.35f),
                    (byte)(borderColor.B * 0.35f),
                    (byte)80);
                DrawLootUiRays(center, _lootUiRotation * 0.25f, darkRayColor, 1.0f, grow);
                DrawLootUiOrbitParticles(center, _lootUiRotation, borderColor, 1.0f, grow);
            }
            DrawPanel(rect, new Color(8, 8, 8), borderColor);
            float titleElapsed = revealDetails ? Math.Max(0.0f, _lootDecodeTimer - 3.5f) : _lootDecodeTimer;
            string titleTyped;
            if (revealDetails)
            {
                string titleLine = $"DECODED. {tierLabel} RECOGNIZED.";
                titleTyped = GetTypingText(titleLine, titleElapsed, 14.0f, false);
            }
            else
            {
                const string baseTitle = "DECODING";
                titleTyped = GetTypingText(baseTitle, titleElapsed, 14.0f, false);
                if (titleTyped.Length == baseTitle.Length)
                {
                    int step = (int)(_lootDecodeTimer * 4.0f) % 6;
                    int dots = step <= 3 ? step : 6 - step;
                    titleTyped += new string('.', dots);
                }
                titleTyped = titleTyped.PadRight("DECODING...".Length);
            }
            DrawCenteredText(titleTyped, rect.Center.X, rect.Y + 18, Color.White, 2);

            string nameLine = revealDetails ? _activeLootBox.Name : RandomDecodeString(Math.Max(12, _activeLootBox.Name.Length));
            string descriptionLine = revealDetails ? GetLootDescription(_activeLootBox.Name) : RandomDecodeString(28);
            Color textColor = revealTier ? tierColor : Color.LightGray;
            int lineY = rect.Y + 72;

            int nameScale = 3;
            DrawCenteredText(nameLine, rect.Center.X, lineY, textColor, nameScale);
            lineY += 24 * nameScale / 2;

            int descScale = 2;
            var descLines = WrapText(descriptionLine, rect.Width - 32, descScale);
            for (int i = 0; i < descLines.Length; i++)
            {
                DrawCenteredText(descLines[i], rect.Center.X, lineY, Color.LightGray, descScale);
                lineY += 16;
            }

            if (revealTier && !_lootTierBurstSpawned)
            {
                SpawnRingBurst(tierColor);
                _lootTierBurstSpawned = true;
            }
        }

        _lootConfirmRect = new Rectangle(rect.Right - 150, rect.Bottom - 36, 120, 24);
        _lootSkipRect = new Rectangle(rect.Right - 280, rect.Bottom - 36, 100, 24);

        if (draw && _lootDecodeTimer >= 3.5f)
        {
            Color confirmColor = _lootConfirmHover ? new Color(30, 90, 30) : new Color(20, 60, 20);
            Color skipColor = _lootSkipHover ? new Color(80, 30, 30) : new Color(60, 20, 20);
            DrawPanel(_lootConfirmRect, confirmColor, Color.White);
            DrawPanel(_lootSkipRect, skipColor, Color.White);
            DrawText("CONFIRM", new XnaVector2(_lootConfirmRect.X + 12, _lootConfirmRect.Y + 4), Color.White, 2);
            DrawText("SKIP", new XnaVector2(_lootSkipRect.X + 22, _lootSkipRect.Y + 4), Color.White, 2);
        }
    }

    private void LayoutOverclocks(int x, int y, int width, bool draw)
    {
        for (int i = 0; i < _overclockChoices.Count; i++)
        {
            var card = _overclockChoices[i];
            card.Rect = new Rectangle(x, y, width, 64);
            bool isHover = i == _hoveredOption;
            if (draw)
            {
                if (_draggingCard != null && _draggingIndex == i)
                {
                    y += 70;
                    continue;
                }
                Color fill = isHover ? new Color(28, 28, 28) : new Color(18, 18, 18);
                DrawOverclockCard(card, card.Rect, true, fill);
            }

            y += 70;
        }
    }

    private void DrawOverclockCard(OverclockCard card, Rectangle rect, bool draw, Color? fillOverride = null)
    {
        if (!draw)
        {
            return;
        }

        Color fill = fillOverride ?? new Color(18, 18, 18);
        DrawPanel(rect, fill, Color.White);
        DrawText(card.Title.ToUpperInvariant(), new XnaVector2(rect.X + 8, rect.Y + 6), card.Color, 2);
        DrawText(card.Category.ToString().ToUpperInvariant(), new XnaVector2(rect.X + 8, rect.Y + 26), Color.LightGray, 2);
        var lines = WrapText(card.Description, rect.Width - 16, 2);
        int lineY = rect.Y + 44;
        for (int i = 0; i < lines.Length && i < 2; i++)
        {
            DrawText(lines[i], new XnaVector2(rect.X + 8, lineY), Color.White, 2);
            lineY += 14;
        }
    }

    private int GetOverclockSlotSize(int menuWidth, int spacing)
    {
        int usable = menuWidth - 32 - spacing * (_overclockSlots.Length - 1);
        return Math.Max(32, usable / _overclockSlots.Length);
    }

    private void DrawOverclockSidebarSlots()
    {
        var viewport = GraphicsDevice.Viewport;
        int menuWidth = 560;
        int slotSpacing = 12;
        int slotSize = GetOverclockSlotSize(menuWidth, slotSpacing);
        int sideX = 16;
        int sideY = 160;

        for (int i = 0; i < _overclockSlots.Length; i++)
        {
            var slotRect = new Rectangle(sideX, sideY + i * (slotSize + slotSpacing), slotSize, slotSize);
            DrawPanel(slotRect, new Color(18, 18, 18), Color.White);
            var card = _overclockSlots[i].Card;
            if (card != null)
            {
                DrawText(card.Title, new XnaVector2(slotRect.X + 6, slotRect.Y + 8), card.Color, 2);
            }
            else
            {
                DrawText("SLOT", new XnaVector2(slotRect.X + 6, slotRect.Y + 8), Color.Gray, 2);
            }
            DrawOverclockUpgradeDots(slotRect, _overclockSlots[i]);
        }
    }

    private void DrawOverclockUpgradeDots(Rectangle slotRect, OverclockSlot slot)
    {
        int dotCount = 5;
        float radius = 3.0f * RenderScale;
        float spacing = radius * 2.6f;
        float totalWidth = dotCount * spacing;
        float startX = slotRect.X + (slotRect.Width - totalWidth) * 0.5f + radius;
        float y = slotRect.Bottom - radius - 4.0f;

        Color empty = slot.Card == null ? new Color(90, 90, 90) : new Color(55, 55, 55);
        Color fill = slot.Card != null ? Color.Lerp(slot.Card.Color, Color.White, 0.15f) : Color.Gray;

        for (int i = 0; i < dotCount; i++)
        {
            float x = startX + i * spacing;
            var pos = new XnaVector2(x, y);
            if (slot.Level > i)
            {
                DrawCircleFilled(pos, radius, fill);
            }
            else
            {
                DrawCircleFilled(pos, radius, empty);
            }
        }
    }

    private static int GetOverclockUpgradeCost(int currentLevel)
    {
        return 50 * (currentLevel + 1);
    }

    private void LayoutPauseMenu(bool draw)
    {
        var viewport = GraphicsDevice.Viewport;
        int width = 360;
        int height = 200;
        int x = (viewport.Width - width) / 2;
        int y = (viewport.Height - height) / 2;
        var rect = new Rectangle(x, y, width, height);

        if (draw)
        {
            DrawPanel(rect, new Color(10, 10, 10), Color.White);
            DrawText("PAUSED", new XnaVector2(rect.X + 16, rect.Y + 14), Color.White, 2);
        }

        string toggleLabel = _isWindowed ? "SWITCH TO FULLSCREEN" : "SWITCH TO WINDOWED";
        string[] options = { toggleLabel, "RESTART RUN", "QUIT GAME" };

        int cursorX = rect.X + 16;
        int cursorY = rect.Y + 44;
        for (int i = 0; i < options.Length; i++)
        {
            var optionRect = new Rectangle(cursorX, cursorY, rect.Width - 32, 18);
            if (draw && (_pauseHovered == i))
            {
                DrawPanel(optionRect, new Color(30, 30, 30), Color.White);
            }

            if (draw)
            {
                DrawText(options[i], new XnaVector2(cursorX + 6, cursorY + 2), Color.White, 2);
            }

            cursorY += 26;
        }

        if (_confirmRestart || _confirmQuit)
        {
            string confirmText = _confirmRestart ? "RESTART RUN?" : "QUIT GAME?";
            int confirmWidth = 260;
            int confirmHeight = 80;
            int confirmX = rect.X + (rect.Width - confirmWidth) / 2;
            int confirmY = rect.Bottom - confirmHeight - 10;
            var confirmRect = new Rectangle(confirmX, confirmY, confirmWidth, confirmHeight);
            if (draw)
            {
                DrawPanel(confirmRect, new Color(20, 20, 20), Color.White);
                DrawText(confirmText, new XnaVector2(confirmRect.X + 12, confirmRect.Y + 10), Color.White, 2);
            }

            _pauseConfirmYesRect = new Rectangle(confirmRect.X + 16, confirmRect.Bottom - 28, 80, 20);
            _pauseConfirmNoRect = new Rectangle(confirmRect.Right - 96, confirmRect.Bottom - 28, 80, 20);

            if (draw)
            {
                Color yesColor = _pauseConfirmYesHover ? new Color(30, 90, 30) : new Color(20, 60, 20);
                Color noColor = _pauseConfirmNoHover ? new Color(80, 30, 30) : new Color(60, 20, 20);
                DrawPanel(_pauseConfirmYesRect, yesColor, Color.White);
                DrawPanel(_pauseConfirmNoRect, noColor, Color.White);
                DrawText("YES", new XnaVector2(_pauseConfirmYesRect.X + 20, _pauseConfirmYesRect.Y + 4), Color.White, 2);
                DrawText("NO", new XnaVector2(_pauseConfirmNoRect.X + 26, _pauseConfirmNoRect.Y + 4), Color.White, 2);
            }
        }
    }

    private void UpdatePauseMenuInput()
    {
        LayoutPauseMenu(false);
        var mouse = Mouse.GetState();
        _pauseHovered = -1;

        int x = (GraphicsDevice.Viewport.Width - 360) / 2 + 16;
        int y = (GraphicsDevice.Viewport.Height - 200) / 2 + 44;
        int width = 360 - 32;
        int height = 18;

        for (int i = 0; i < 3; i++)
        {
            var rect = new Rectangle(x, y + i * 26, width, height);
            if (rect.Contains(mouse.Position))
            {
                _pauseHovered = i;
                break;
            }
        }

        _pauseConfirmYesHover = _pauseConfirmYesRect.Contains(mouse.Position);
        _pauseConfirmNoHover = _pauseConfirmNoRect.Contains(mouse.Position);

        bool click = mouse.LeftButton == ButtonState.Pressed && _previousMouse.LeftButton == ButtonState.Released;
        if (!click)
        {
            return;
        }

        if (_confirmRestart || _confirmQuit)
        {
            if (_pauseConfirmYesHover)
            {
                if (_confirmRestart)
                {
                    RestartRun();
                }
                else if (_confirmQuit)
                {
                    Exit();
                }
            }
            else if (_pauseConfirmNoHover)
            {
                _confirmRestart = false;
                _confirmQuit = false;
            }

            return;
        }

        if (_pauseHovered == 0)
        {
            ApplyWindowed(!_isWindowed);
            _graphics.ApplyChanges();
            _pauseHovered = -1;
        }
        else if (_pauseHovered == 1)
        {
            _confirmRestart = true;
            _confirmQuit = false;
        }
        else if (_pauseHovered == 2)
        {
            _confirmQuit = true;
            _confirmRestart = false;
        }
    }

    private void RestartRun()
    {
        _pauseMenuActive = false;
        _confirmRestart = false;
        _confirmQuit = false;
        _lootUiActive = false;
        _upgradeMenuActive = false;
        _hoveredOption = -1;
        _activeLootBox = null;
        _engine = new EngineGame();
        _context = BuildRunContext();
    }

    private void ApplyWindowed(bool windowed)
    {
        _isWindowed = windowed;
        if (windowed)
        {
            Window.IsBorderless = false;
            _graphics.IsFullScreen = false;
            _graphics.PreferredBackBufferWidth = _windowedWidth;
            _graphics.PreferredBackBufferHeight = _windowedHeight;
        }
        else
        {
            _windowedWidth = _graphics.PreferredBackBufferWidth;
            _windowedHeight = _graphics.PreferredBackBufferHeight;
            Window.IsBorderless = true;
            _graphics.IsFullScreen = false;
            var display = GraphicsDevice.DisplayMode;
            _graphics.PreferredBackBufferWidth = display.Width;
            _graphics.PreferredBackBufferHeight = display.Height;
        }
    }

    private void ApplyLoot(LootBox lootBox)
    {
        var stats = _context.World.PlayerTower.Stats;
        SpawnLootPulse(lootBox.Position, lootBox.Tier);

        switch (lootBox.Tier)
        {
            case LootBox.LootTier.Node:
                IncrementCount(stats.Nodes, lootBox.Name);
                ApplyNode(lootBox.Name, stats);
                break;
            case LootBox.LootTier.Module:
                IncrementCount(stats.Modules, lootBox.Name);
                ApplyModule(lootBox.Name, stats);
                break;
            case LootBox.LootTier.Matrix:
                IncrementCount(stats.Matrices, lootBox.Name);
                ApplyMatrix(lootBox.Name, stats);
                break;
            case LootBox.LootTier.Protocol:
                IncrementCount(stats.Protocols, lootBox.Name);
                ApplyProtocol(lootBox.Name, stats);
                break;
            case LootBox.LootTier.Kernel:
                IncrementCount(stats.Kernels, lootBox.Name);
                ApplyKernel(lootBox.Name, stats);
                break;
        }
    }

    private void ApplyNode(string name, PlayerStats stats)
    {
        switch (name)
        {
            case "Targeting Node":
                stats.Damage *= 1.03f;
                break;
            case "Cooling Node":
                stats.FireRate *= 1.03f;
                break;
            case "Reinforced Plating Node":
                float previousMax = stats.MaxHealth;
                stats.MaxHealth *= 1.05f;
                stats.CurrentHealth += stats.MaxHealth - previousMax;
                break;
            case "Power Routing Node":
                stats.CurrencyPerSecond += 2.0f;
                break;
            case "Precision Node":
                stats.CritChance += 0.01f;
                break;
        }
    }

    private void ApplyModule(string name, PlayerStats stats)
    {
        switch (name)
        {
            case "Optimization Module":
                stats.HasOptimizationModule = true;
                break;
            case "Chain Module":
                stats.ChainChance += 0.15f;
                break;
            case "Salvage Module":
                stats.SalvageChance += 0.10f;
                break;
            case "Execution Module":
                stats.ExecuteBonusDamage += 0.30f;
                break;
            case "Armor-Piercing Module":
                stats.ArmorPiercePercent += 0.15f;
                break;
        }
    }

    private void ApplyMatrix(string name, PlayerStats stats)
    {
        switch (name)
        {
            case "Feedback Matrix":
                stats.HasFeedbackMatrix = true;
                break;
            case "Propagation Matrix":
                stats.HasPropagationMatrix = true;
                stats.ChainDamageMultiplier = 0.6f;
                break;
            case "Entropy Matrix":
                stats.HasEntropyMatrix = true;
                break;
            case "Replication Matrix":
                stats.HasReplicationMatrix = true;
                break;
            case "Conversion Matrix":
                stats.HasConversionMatrix = true;
                stats.OverkillToCurrencyRate = 0.2f;
                break;
        }
    }

    private void ApplyProtocol(string name, PlayerStats stats)
    {
        switch (name)
        {
            case "Emergency Override Protocol":
                stats.HasEmergencyOverride = true;
                break;
            case "Recursive Fire Protocol":
                stats.HasRecursiveFire = true;
                break;
            case "Kill Directive Protocol":
                stats.HasKillDirective = true;
                break;
            case "Temporal Lock Protocol":
                stats.HasTemporalLock = true;
                break;
            case "Aggression Loop Protocol":
                stats.HasAggressionLoop = true;
                break;
        }
    }

    private void ApplyKernel(string name, PlayerStats stats)
    {
        switch (name)
        {
            case "Perpetual Kernel":
                stats.HasPerpetualKernel = true;
                break;
            case "Singularity Kernel":
                stats.HasSingularityKernel = true;
                break;
            case "Core Rewrite Kernel":
                if (!stats.HasCoreRewriteKernel)
                {
                    float critChance = stats.CritChance;
                    stats.CritChance = 0.0f;
                    stats.CritRatio += critChance * 2.0f;
                }
                stats.HasCoreRewriteKernel = true;
                break;
            case "Autonomous Kernel":
                stats.HasAutonomousKernel = true;
                break;
            case "Admin Kernel":
                stats.HasAdminKernel = true;
                break;
        }
    }

    private void SpawnLootPulse(EngineVector2 position, LootBox.LootTier tier)
    {
        var color = GetTierColor(tier);
        for (int i = 0; i < 4; i++)
        {
            _lootPulses.Add(new LootPulse
            {
                Position = position,
                AgeSeconds = -0.1f * i,
                LifetimeSeconds = 0.9f,
                Color = color,
                Seed = _uiRandom.Next(1, int.MaxValue)
            });
        }
    }

    private void UpdateLootPulses(float dt)
    {
        for (int i = _lootPulses.Count - 1; i >= 0; i--)
        {
            var pulse = _lootPulses[i];
            pulse.AgeSeconds += dt;
            if (pulse.AgeSeconds > pulse.LifetimeSeconds)
            {
                _lootPulses.RemoveAt(i);
            }
            else
            {
                _lootPulses[i] = pulse;
            }
        }
    }

    private void DrawLootPulses()
    {
        for (int i = 0; i < _lootPulses.Count; i++)
        {
            var pulse = _lootPulses[i];
            if (pulse.AgeSeconds < 0.0f)
            {
                continue;
            }

            float t = Math.Clamp(pulse.AgeSeconds / pulse.LifetimeSeconds, 0.0f, 1.0f);
            float radius = (12.0f + 48.0f * t) * RenderScale;
            float fade = 1.0f - t;
            float smooth = fade * fade * (3.0f - 2.0f * fade);
            byte alpha = (byte)(220 * smooth);
            byte fadeR = (byte)(pulse.Color.R * smooth);
            byte fadeG = (byte)(pulse.Color.G * smooth);
            byte fadeB = (byte)(pulse.Color.B * smooth);
            var color = new Color(fadeR, fadeG, fadeB, alpha);
            var center = ToScreen(pulse.Position);
            DrawHexagon(center, radius, color, (int)Math.Max(1.0f, 3.0f * RenderScale));

            int particleCount = 10;
            for (int p = 0; p < particleCount; p++)
            {
                float randA = Hash01(pulse.Seed, p);
                float randB = Hash01(pulse.Seed, p + 11);
                float randC = Hash01(pulse.Seed, p + 23);
                float angle = randA * MathHelper.TwoPi;
                float speed = 24.0f + 50.0f * randB;
                float size = (1.4f + 2.2f * randC) * RenderScale;
                float travel = speed * t;
                var pos = new XnaVector2(center.X + (float)Math.Cos(angle) * travel, center.Y + (float)Math.Sin(angle) * travel);
                byte pAlpha = (byte)(200 * smooth);
                var particleColor = new Color(fadeR, fadeG, fadeB, pAlpha);
                DrawCircleFilled(pos, size, particleColor);
            }

            int rayCount = 5;
            for (int r = 0; r < rayCount; r++)
            {
                float randA = Hash01(pulse.Seed, 40 + r);
                float randB = Hash01(pulse.Seed, 60 + r);
                float angle = randA * MathHelper.TwoPi;
                float length = (40.0f + 60.0f * randB) * t * RenderScale;
                var end = new XnaVector2(center.X + (float)Math.Cos(angle) * length, center.Y + (float)Math.Sin(angle) * length);
                byte rAlpha = (byte)(160 * smooth);
                var rayColor = new Color(fadeR, fadeG, fadeB, rAlpha);
                DrawLine(center, end, (int)Math.Max(1.0f, 2.0f * RenderScale), rayColor);
            }
        }
    }

    private static float Hash01(int seed, int index)
    {
        unchecked
        {
            uint x = (uint)(seed * 73856093 ^ index * 19349663);
            x ^= x >> 13;
            x *= 1274126177;
            x ^= x >> 16;
            return (x & 0x00FFFFFF) / (float)0x00FFFFFF;
        }
    }

    private static string GetTierLabel(LootBox.LootTier tier)
    {
        return tier switch
        {
            LootBox.LootTier.Node => "NODE",
            LootBox.LootTier.Module => "MODULE",
            LootBox.LootTier.Matrix => "MATRIX",
            LootBox.LootTier.Protocol => "PROTOCOL",
            LootBox.LootTier.Kernel => "KERNEL",
            _ => "LOOT"
        };
    }

    private static Color GetTierColor(LootBox.LootTier tier)
    {
        return tier switch
        {
            LootBox.LootTier.Node => new Color(60, 200, 90),
            LootBox.LootTier.Module => Color.DodgerBlue,
            LootBox.LootTier.Matrix => new Color(170, 90, 255),
            LootBox.LootTier.Protocol => Color.Red,
            LootBox.LootTier.Kernel => new Color(255, 200, 50),
            _ => Color.White
        };
    }

    private static string GetLootDescription(string name)
    {
        return name switch
        {
            "Targeting Node" => "+3% damage",
            "Cooling Node" => "+3% attack speed",
            "Reinforced Plating Node" => "+5% max HP",
            "Power Routing Node" => "+ $2 per second",
            "Precision Node" => "+1% crit chance",
            "Optimization Module" => "+20% attack speed while HP > 70%",
            "Chain Module" => "Attacks have a 15% chance to hit a second enemy",
            "Salvage Module" => "Killing an enemy has a 10% chance to restore 1 HP",
            "Execution Module" => "Deal +30% damage to enemies below 30% HP",
            "Armor-Piercing Module" => "Ignore 15% enemy defense",
            "Feedback Matrix" => "Each crit grants +1% attack speed for 5s (stacks, max 15)",
            "Propagation Matrix" => "Chain hits deal 60% damage instead of 50%",
            "Entropy Matrix" => "Gain +2% damage every 10 seconds, lose 1% max HP every 10 seconds",
            "Replication Matrix" => "Every 8th attack fires an additional projectile",
            "Conversion Matrix" => "20% of overkill damage is converted into $",
            "Emergency Override Protocol" => "When HP reaches 0, become invulnerable for 2s (120s cooldown)",
            "Recursive Fire Protocol" => "Chain attacks can re-target enemies already hit",
            "Kill Directive Protocol" => "Each enemy killed permanently increases damage by 0.15% (this run)",
            "Temporal Lock Protocol" => "Enemies hit are slowed by 35% for 1.5s",
            "Aggression Loop Protocol" => "Each kill reduces attack cooldown by 0.05s for 3s (stacks)",
            "Perpetual Kernel" => "Buffs no longer expire, but decay at 50% effectiveness over time",
            "Singularity Kernel" => "Enemy spawn rate increases by 25%, rewards increase by 40%",
            "Core Rewrite Kernel" => "Crit chance is converted into crit damage at 200% efficiency",
            "Autonomous Kernel" => "The tower continues firing while stunned, frozen, or disabled",
            "Admin Kernel" => "Protocol effects trigger twice, incoming damage is increased by 60%",
            _ => string.Empty
        };
    }

    private void CloseLootUi()
    {
        _lootUiActive = false;
        _activeLootBox = null;
        _lootDecodeTimer = 0.0f;
        _lootDecodeText = string.Empty;
        _lootUiRotation = 0.0f;
        _lootConfirmHover = false;
        _lootSkipHover = false;
        _lootTierBurstSpawned = false;
    }

    private string RandomDecodeString(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789@#$%";
        char[] buffer = new char[length];
        for (int i = 0; i < length; i++)
        {
            buffer[i] = chars[_uiRandom.Next(chars.Length)];
        }

        return new string(buffer);
    }

    private void IncrementCount(Dictionary<string, int> map, string key)
    {
        if (map.TryGetValue(key, out int value))
        {
            map[key] = value + 1;
            return;
        }

        map[key] = 1;
    }

    private List<OverclockCard> BuildOverclockPool()
    {
        return new List<OverclockCard>
        {
            new OverclockCard(
                "capacitor",
                "Capacitor",
                "Energy shield regen rate +25%",
                OverclockCategory.Shield,
                new Color(120, 200, 255),
                stats => { stats.ShieldRegenRate *= 1.25f; },
                stats => { stats.ShieldRegenRate /= 1.25f; }
            ),
            new OverclockCard(
                "recharge_delay",
                "Recharge Delay Reduction",
                "Shield recharge delay -0.5s",
                OverclockCategory.Shield,
                new Color(120, 200, 255),
                stats => { stats.ShieldRegenDelaySeconds = Math.Max(0.0f, stats.ShieldRegenDelaySeconds - 0.5f); },
                stats => { stats.ShieldRegenDelaySeconds += 0.5f; }
            ),
            new OverclockCard(
                "overshield",
                "Overshield",
                "Max energy shield +20%",
                OverclockCategory.Shield,
                new Color(120, 200, 255),
                stats =>
                {
                    float oldMax = stats.ShieldMax;
                    stats.ShieldMax *= 1.2f;
                    stats.ShieldCurrent = Math.Min(stats.ShieldMax, stats.ShieldCurrent + (stats.ShieldMax - oldMax));
                },
                stats =>
                {
                    stats.ShieldMax /= 1.2f;
                    if (stats.ShieldCurrent > stats.ShieldMax)
                    {
                        stats.ShieldCurrent = stats.ShieldMax;
                    }
                }
            ),
            new OverclockCard(
                "system_accel",
                "System Acceleration",
                "Global simulation speed +8%",
                OverclockCategory.Tempo,
                new Color(255, 190, 120),
                stats => { stats.TimeScaleMultiplier *= 1.08f; },
                stats => { stats.TimeScaleMultiplier /= 1.08f; }
            ),
            new OverclockCard(
                "cooldown_comp",
                "Cooldown Compression",
                "Tower attack cooldown -10%",
                OverclockCategory.Tempo,
                new Color(255, 190, 120),
                stats => { stats.CooldownCompressionMultiplier *= 0.9f; },
                stats => { stats.CooldownCompressionMultiplier /= 0.9f; }
            ),
            new OverclockCard(
                "resource_tick",
                "Resource Tick Boost",
                "Passive resource gain +15%",
                OverclockCategory.Tempo,
                new Color(255, 190, 120),
                stats => { stats.ResourceTickMultiplier *= 1.15f; },
                stats => { stats.ResourceTickMultiplier /= 1.15f; }
            ),
            new OverclockCard(
                "damage_smoothing",
                "Damage Smoothing",
                "Incoming damage -6%",
                OverclockCategory.Stability,
                new Color(140, 255, 160),
                stats => { stats.DamageTakenMultiplier *= 0.94f; },
                stats => { stats.DamageTakenMultiplier /= 0.94f; }
            ),
            new OverclockCard(
                "emergency_shield",
                "Emergency Shield",
                "When HP < 30%, restore 15% shield (45s CD)",
                OverclockCategory.Stability,
                new Color(140, 255, 160),
                stats => { stats.HasEmergencyShield = true; },
                stats => { stats.HasEmergencyShield = false; stats.EmergencyShieldTimer = 0.0f; }
            ),
            new OverclockCard(
                "auto_repair",
                "Auto-Repair",
                "Regen 0.4% max HP/s while shield > 50%",
                OverclockCategory.Stability,
                new Color(140, 255, 160),
                stats => { stats.HasAutoRepair = true; stats.AutoRepairRate = 0.004f; },
                stats => { stats.HasAutoRepair = false; stats.AutoRepairRate = 0.0f; }
            )
        };
    }

    private XnaVector2 ToScreen(EngineVector2 worldPos)
    {
        var viewport = GraphicsDevice.Viewport;
        float centerX = viewport.Width * 0.5f;
        float centerY = viewport.Height * 0.5f;
        return new XnaVector2(centerX + worldPos.X * _worldScale, centerY + worldPos.Y * _worldScale);
    }

    private EngineVector2 ToWorld(XnaVector2 screenPos)
    {
        var viewport = GraphicsDevice.Viewport;
        float centerX = viewport.Width * 0.5f;
        float centerY = viewport.Height * 0.5f;
        return new EngineVector2((screenPos.X - centerX) / _worldScale, (screenPos.Y - centerY) / _worldScale);
    }

    private void DrawCircle(XnaVector2 center, float radius, Color color)
    {
        float size = radius * 2.0f;
        var rect = new Rectangle((int)(center.X - radius), (int)(center.Y - radius), (int)size, (int)size);
        _spriteBatch.Draw(_pixel, rect, color);
    }

    private void DrawSquare(XnaVector2 center, float halfSize, Color color)
    {
        float size = halfSize * 2.0f;
        var rect = new Rectangle((int)(center.X - halfSize), (int)(center.Y - halfSize), (int)size, (int)size);
        _spriteBatch.Draw(_pixel, rect, color);
    }

    private void DrawCircleFilled(XnaVector2 center, float radius, Color color)
    {
        int r = (int)radius;
        for (int y = -r; y <= r; y++)
        {
            int rowWidth = (int)Math.Sqrt(r * r - y * y);
            var rect = new Rectangle((int)(center.X - rowWidth), (int)(center.Y + y), rowWidth * 2, 1);
            _spriteBatch.Draw(_pixel, rect, color);
        }
    }

    private void DrawRing(XnaVector2 center, float radius, Color color)
    {
        int segments = 64;
        float step = (float)(Math.PI * 2.0 / segments);
        float thickness = 2.0f * RenderScale;

        for (int i = 0; i < segments; i++)
        {
            float angle = step * i;
            float x = center.X + (float)Math.Cos(angle) * radius;
            float y = center.Y + (float)Math.Sin(angle) * radius;
            var rect = new Rectangle((int)(x - thickness * 0.5f), (int)(y - thickness * 0.5f), (int)thickness, (int)thickness);
            _spriteBatch.Draw(_pixel, rect, color);
        }
    }

    private void DrawHexagon(XnaVector2 center, float radius, Color color, int thickness)
    {
        DrawHexagon(center, radius, 0.0f, color, thickness);
    }

    private void DrawHexagon(XnaVector2 center, float radius, float rotation, Color color, int thickness)
    {
        XnaVector2[] points = new XnaVector2[6];
        for (int i = 0; i < 6; i++)
        {
            float angle = rotation + (float)(Math.PI / 3.0 * i);
            points[i] = new XnaVector2(center.X + (float)Math.Cos(angle) * radius, center.Y + (float)Math.Sin(angle) * radius);
        }

        for (int i = 0; i < 6; i++)
        {
            var a = points[i];
            var b = points[(i + 1) % 6];
            DrawLine(a, b, thickness, color);
        }
    }

    private void DrawLootRays(XnaVector2 center, float radius, Color color, float rotation, int rays, float lengthScale, float alphaScale)
    {
        for (int i = 0; i < rays; i++)
        {
            float angle = rotation + (float)(Math.PI * 2.0 * i / rays);
            float variance = 0.85f + 0.3f * (float)Math.Sin(rotation * 1.7f + i * 0.9f);
            float length = radius * 2.2f * lengthScale * variance;
            var end = new XnaVector2(center.X + (float)Math.Cos(angle) * length, center.Y + (float)Math.Sin(angle) * length);
            byte alpha = (byte)(color.A * alphaScale);
            var rayColor = new Color(color.R, color.G, color.B, alpha);
            DrawLine(center, end, (int)Math.Max(1.0f, 2.0f * RenderScale), rayColor);
        }
    }

    private void DrawLootUiRays(XnaVector2 center, float rotation, Color color, float thicknessScale = 1.0f, float grow = 1.0f)
    {
        float baseRadius = 220.0f;
        int rays = 26;
        for (int i = 0; i < rays; i++)
        {
            float angle = rotation + (float)(Math.PI * 2.0 * i / rays);
            float variance = 0.55f + 0.7f * (0.5f + 0.5f * (float)Math.Sin(rotation * 0.9f + i * 1.4f));
            float jitter = 0.92f + 0.08f * (float)Math.Sin(rotation * 1.6f + i * 0.8f);
            float length = baseRadius * (1.4f + variance) * jitter * grow;
            var end = new XnaVector2(center.X + (float)Math.Cos(angle) * length, center.Y + (float)Math.Sin(angle) * length);
            byte alpha = (byte)(color.A * 0.35f);
            var rayColor = new Color(color.R, color.G, color.B, alpha);
            int thickness = (int)Math.Max(1.0f, 2.0f * RenderScale * thicknessScale);
            int glowThickness = thickness + (int)Math.Ceiling(2.0f * thicknessScale);
            byte glowAlpha = (byte)Math.Min(255, alpha + 80);
            var glowColor = new Color(color.R, color.G, color.B, glowAlpha);
            DrawLine(center, end, glowThickness, glowColor);
            DrawLine(center, end, thickness, rayColor);
        }
    }

    private void DrawLootBurstParticles(XnaVector2 center, Color color, float ageSeconds, int seed)
    {
        float burstDuration = 0.6f;
        if (ageSeconds > burstDuration)
        {
            return;
        }

        float t = Math.Clamp(ageSeconds / burstDuration, 0.0f, 1.0f);
        float eased = t * t;
        int count = 10;
        for (int i = 0; i < count; i++)
        {
            float angle = (float)(Math.PI * 2.0 * i / count) + seed * 0.01f;
            float radius = (6.0f + 18.0f * eased) * RenderScale;
            float size = (2.0f + 2.0f * (1.0f - t)) * RenderScale;
            var pos = new XnaVector2(center.X + (float)Math.Cos(angle) * radius, center.Y + (float)Math.Sin(angle) * radius);
            byte alpha = (byte)(180 * (1.0f - t));
            var burstColor = new Color(color.R, color.G, color.B, alpha);
            DrawCircleFilled(pos, size, burstColor);
        }
    }

    private void DrawLootUiOrbitParticles(XnaVector2 center, float rotation, Color color, float sizeScale = 1.0f, float grow = 1.0f)
    {
        int count = 20;
        for (int i = 0; i < count; i++)
        {
            float speed = 0.18f + 0.035f * i;
            float angle = rotation * speed + i * 0.6f;
            float radius = (150.0f + i * 14.0f) * grow;
            float size = (2.0f + 0.22f * i) * RenderScale * sizeScale * (0.35f + 0.65f * grow);
            var pos = new XnaVector2(center.X + (float)Math.Cos(angle) * radius, center.Y + (float)Math.Sin(angle) * radius);
            byte alpha = (byte)(120 + (i % 3) * 40);
            var tint = new Color(color.R, color.G, color.B, alpha);
            var glowTint = new Color(color.R, color.G, color.B, (byte)Math.Min(255, alpha + 60));
            switch (i % 3)
            {
                case 0:
                    DrawSquare(pos, size * 1.8f, glowTint);
                    DrawSquare(pos, size, tint);
                    break;
                case 1:
                    DrawTriangle(pos, size * 1.6f, glowTint);
                    DrawTriangle(pos, size * 0.9f, tint);
                    break;
                default:
                    DrawHexagon(pos, size * 1.4f, glowTint, (int)Math.Max(1.0f, 2.0f * RenderScale));
                    DrawHexagon(pos, size * 0.8f, tint, (int)Math.Max(1.0f, 1.5f * RenderScale));
                    break;
            }
        }
    }

    private void DrawDebugToggles()
    {
        string speed = _debugSpeed5x ? "ON" : "OFF";
        string damage = _debugDamage30x ? "ON" : "OFF";
        DrawText($"F2 SPEED x5: {speed}", new XnaVector2(12, 10), Color.White, 2);
        DrawText($"F3 DAMAGE x30: {damage}", new XnaVector2(12, 30), Color.White, 2);
    }

    private float GetLootUiEffectGrow()
    {
        float t = Math.Clamp((_lootDecodeTimer - 3.7f) / 0.25f, 0.0f, 1.0f);
        return t * t * (3.0f - 2.0f * t);
    }

    private void SpawnFloatingText(string text, XnaVector2 position, Color color, float durationSeconds, float scaleMultiplier, float holdSeconds)
    {
        _floatingTexts.Add(new FloatingText
        {
            Position = position,
            AgeSeconds = 0.0f,
            DurationSeconds = durationSeconds,
            HoldSeconds = holdSeconds,
            Text = text,
            Color = color,
            ScaleMultiplier = scaleMultiplier
        });
    }

    private void UpdateFloatingTexts(float dt)
    {
        for (int i = _floatingTexts.Count - 1; i >= 0; i--)
        {
            var text = _floatingTexts[i];
            text.AgeSeconds += dt;
            if (text.AgeSeconds >= text.DurationSeconds)
            {
                _floatingTexts.RemoveAt(i);
            }
            else
            {
                _floatingTexts[i] = text;
            }
        }
    }

    private void DrawFloatingTexts()
    {
        for (int i = 0; i < _floatingTexts.Count; i++)
        {
            var text = _floatingTexts[i];
            float hold = Math.Clamp(text.HoldSeconds, 0.0f, text.DurationSeconds);
            float t = text.DurationSeconds <= 0.0f
                ? 1.0f
                : Math.Clamp((text.AgeSeconds - hold) / Math.Max(0.001f, text.DurationSeconds - hold), 0.0f, 1.0f);
            float ease = 1.0f - t;
            float scale = Math.Max(0.2f, 2.2f * ease * ease * text.ScaleMultiplier);
            byte alpha = (byte)(255 * ease);
            var color = new Color(text.Color.R, text.Color.G, text.Color.B, alpha);
            float textWidth = 6.0f * scale * text.Text.Length;
            float rise = 12.0f * t;
            var textPos = new XnaVector2(text.Position.X - textWidth * 0.5f, text.Position.Y - rise);
            DrawTextScaled(text.Text, textPos, color, scale);
        }
    }

    private void SpawnCoinBurst(XnaVector2 position)
    {
        int count = 36;
        for (int i = 0; i < count; i++)
        {
            float angle = (float)(Math.PI * 2.0 * i / count) + (float)_uiRandom.NextDouble() * 0.4f;
            float speed = 180.0f + 120.0f * (float)_uiRandom.NextDouble();
            var velocity = new XnaVector2((float)Math.Cos(angle) * speed, (float)Math.Sin(angle) * speed);
            float sizeScale = 1.0f + 1.5f * (float)_uiRandom.NextDouble();
            _coinBursts.Add(new CoinBurst
            {
                Position = position,
                Velocity = velocity,
                AgeSeconds = 0.0f,
                DurationSeconds = 0.5f + 0.25f * (float)_uiRandom.NextDouble(),
                Size = (2.2f + 1.4f * (float)_uiRandom.NextDouble()) * RenderScale * sizeScale
            });
        }
    }

    private void UpdateCoinBursts(float dt)
    {
        for (int i = _coinBursts.Count - 1; i >= 0; i--)
        {
            var burst = _coinBursts[i];
            burst.AgeSeconds += dt;
            burst.Position += burst.Velocity * dt;
            burst.Velocity *= 0.92f;
            if (burst.AgeSeconds >= burst.DurationSeconds)
            {
                _coinBursts.RemoveAt(i);
            }
            else
            {
                _coinBursts[i] = burst;
            }
        }
    }

    private void DrawCoinBursts()
    {
        for (int i = 0; i < _coinBursts.Count; i++)
        {
            var burst = _coinBursts[i];
            float t = Math.Clamp(burst.AgeSeconds / burst.DurationSeconds, 0.0f, 1.0f);
            float fade = 1.0f - t;
            byte alpha = (byte)(220 * fade);
            var color = new Color((byte)255, (byte)210, (byte)90, (byte)alpha);
            DrawCircleFilled(burst.Position, burst.Size * (0.8f + 0.4f * fade), color);
        }
    }

    private string[] WrapText(string text, int maxWidth, int scale)
    {
        int maxChars = Math.Max(1, maxWidth / (6 * scale));
        var words = text.Split(' ');
        var lines = new List<string>();
        string current = string.Empty;

        for (int i = 0; i < words.Length; i++)
        {
            string candidate = string.IsNullOrEmpty(current) ? words[i] : $"{current} {words[i]}";
            if (candidate.Length > maxChars && !string.IsNullOrEmpty(current))
            {
                lines.Add(current);
                current = words[i];
            }
            else
            {
                current = candidate;
            }
        }

        if (!string.IsNullOrEmpty(current))
        {
            lines.Add(current);
        }

        return lines.ToArray();
    }

    private static string GetTypingText(string fullText, float elapsedSeconds, float charsPerSecond, bool loop)
    {
        if (string.IsNullOrEmpty(fullText))
        {
            return string.Empty;
        }

        int maxChars = fullText.Length;
        int count = (int)Math.Floor(elapsedSeconds * charsPerSecond);
        if (loop)
        {
            count %= (maxChars + 1);
        }
        else
        {
            count = Math.Clamp(count, 0, maxChars);
        }

        return fullText.Substring(0, count);
    }

    private void DrawCenteredText(string text, int centerX, int y, Color color, int scale)
    {
        int textWidth = text.Length * 6 * scale;
        int x = centerX - textWidth / 2;
        DrawText(text, new XnaVector2(x, y), color, scale);
    }

    private void DrawTriangle(XnaVector2 center, float radius, Color color)
    {
        XnaVector2 top = new XnaVector2(center.X, center.Y - radius);
        XnaVector2 left = new XnaVector2(center.X - radius, center.Y + radius);
        XnaVector2 right = new XnaVector2(center.X + radius, center.Y + radius);
        DrawFilledTriangle(top, left, right, color);
    }

    private void DrawFilledTriangle(XnaVector2 a, XnaVector2 b, XnaVector2 c, Color color)
    {
        // Sort by Y
        if (b.Y < a.Y) (a, b) = (b, a);
        if (c.Y < a.Y) (a, c) = (c, a);
        if (c.Y < b.Y) (b, c) = (c, b);

        float totalHeight = c.Y - a.Y;
        if (totalHeight <= 0.0f)
        {
            return;
        }

        float segmentHeight = b.Y - a.Y;
        float totalHeightInv = 1.0f / totalHeight;

        for (int y = (int)Math.Round(a.Y); y <= (int)Math.Round(c.Y); y++)
        {
            bool secondHalf = y > b.Y || segmentHeight == 0;
            float segment = secondHalf ? (c.Y - b.Y) : segmentHeight;
            if (segment == 0)
            {
                continue;
            }

            float alpha = (y - a.Y) * totalHeightInv;
            float beta = (y - (secondHalf ? b.Y : a.Y)) / segment;

            XnaVector2 aPoint = new XnaVector2(
                a.X + (c.X - a.X) * alpha,
                a.Y + (c.Y - a.Y) * alpha);
            XnaVector2 bPoint = secondHalf
                ? new XnaVector2(b.X + (c.X - b.X) * beta, b.Y + (c.Y - b.Y) * beta)
                : new XnaVector2(a.X + (b.X - a.X) * beta, a.Y + (b.Y - a.Y) * beta);

            if (aPoint.X > bPoint.X)
            {
                (aPoint, bPoint) = (bPoint, aPoint);
            }

            var rect = new Rectangle((int)aPoint.X, y, (int)(bPoint.X - aPoint.X + 1), 1);
            _spriteBatch.Draw(_pixel, rect, color);
        }
    }

    private void DrawLine(XnaVector2 start, XnaVector2 end, int thickness, Color color)
    {
        var edge = end - start;
        float angle = (float)Math.Atan2(edge.Y, edge.X);
        float length = edge.Length();
        var rect = new Rectangle((int)start.X, (int)start.Y, (int)length, thickness);
        _spriteBatch.Draw(_pixel, rect, null, color, angle, XnaVector2.Zero, SpriteEffects.None, 0);
    }

    private void DrawPanel(Rectangle rect, Color fill, Color border)
    {
        _spriteBatch.Draw(_pixel, rect, fill);
        DrawRectOutline(rect, border);
    }

    private void DrawRectOutline(Rectangle rect, Color color)
    {
        _spriteBatch.Draw(_pixel, new Rectangle(rect.X, rect.Y, rect.Width, 1), color);
        _spriteBatch.Draw(_pixel, new Rectangle(rect.X, rect.Bottom - 1, rect.Width, 1), color);
        _spriteBatch.Draw(_pixel, new Rectangle(rect.X, rect.Y, 1, rect.Height), color);
        _spriteBatch.Draw(_pixel, new Rectangle(rect.Right - 1, rect.Y, 1, rect.Height), color);
    }

    private void DrawText(string text, XnaVector2 position, Color color, int scale)
    {
        float x = position.X;
        float y = position.Y;
        string upper = text.ToUpperInvariant();

        for (int i = 0; i < upper.Length; i++)
        {
            char c = upper[i];
            if (c == '\n')
            {
                y += 8 * scale;
                x = position.X;
                continue;
            }

            if (!Font.TryGetValue(c, out var glyph))
            {
                x += 6 * scale;
                continue;
            }

            for (int row = 0; row < glyph.Length; row++)
            {
                string line = glyph[row];
                for (int col = 0; col < line.Length; col++)
                {
                    if (line[col] != '1')
                    {
                        continue;
                    }

                    var rect = new Rectangle((int)(x + col * scale), (int)(y + row * scale), scale, scale);
                    _spriteBatch.Draw(_pixel, rect, color);
                }
            }

            x += 6 * scale;
        }
    }

    private void DrawTextScaled(string text, XnaVector2 position, Color color, float scale)
    {
        float x = position.X;
        float y = position.Y;
        string upper = text.ToUpperInvariant();

        for (int i = 0; i < upper.Length; i++)
        {
            char c = upper[i];
            if (c == '\n')
            {
                y += 8.0f * scale;
                x = position.X;
                continue;
            }

            if (!Font.TryGetValue(c, out var glyph))
            {
                x += 6.0f * scale;
                continue;
            }

            for (int row = 0; row < glyph.Length; row++)
            {
                string line = glyph[row];
                for (int col = 0; col < line.Length; col++)
                {
                    if (line[col] != '1')
                    {
                        continue;
                    }

                    var pos = new XnaVector2(x + col * scale, y + row * scale);
                    _spriteBatch.Draw(_pixel, pos, null, color, 0.0f, XnaVector2.Zero, new XnaVector2(scale, scale), SpriteEffects.None, 0.0f);
                }
            }

            x += 6.0f * scale;
        }
    }

    private void DrawStar(XnaVector2 center, float size, Color color)
    {
        int s = (int)size;
        _spriteBatch.Draw(_pixel, new Rectangle((int)(center.X - s), (int)center.Y, s * 2, 1), color);
        _spriteBatch.Draw(_pixel, new Rectangle((int)center.X, (int)(center.Y - s), 1, s * 2), color);
        _spriteBatch.Draw(_pixel, new Rectangle((int)(center.X - s * 0.7f), (int)(center.Y - s * 0.7f), 1, (int)(s * 1.4f)), color);
        _spriteBatch.Draw(_pixel, new Rectangle((int)(center.X + s * 0.7f), (int)(center.Y - s * 0.7f), 1, (int)(s * 1.4f)), color);
    }
}
