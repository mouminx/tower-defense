using System;
using IdleTowerDefense.Game.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace IdleTowerDefense.Game.UI
{
    public sealed class HudView
    {
        private float _moneyFlashTimer;
        private float _moneyShakeTimer;
        private float _moneyShakePhase;
        private float _healthShakeTimer;
        private float _healthShakePhase;
        private float _xpDisplayRatio;
        private float _uiPulseSeconds;
        private const int UiScale = 3;
        private const int InventoryScale = 3;
        private const int TooltipScale = 2;

        private struct InventoryItem
        {
            public Rectangle Rect;
            public string Name;
            public string Description;
            public Color CountColor;
            public int Count;
        }

        private static readonly System.Collections.Generic.Dictionary<string, string> UpgradeDescriptions = new System.Collections.Generic.Dictionary<string, string>
        {
            ["Targeting Node"] = "+3% damage",
            ["Cooling Node"] = "+3% attack speed",
            ["Reinforced Plating Node"] = "+5% max HP",
            ["Power Routing Node"] = "+ $2 per second",
            ["Precision Node"] = "+1% crit chance",
            ["Optimization Module"] = "+20% attack speed while HP > 70%",
            ["Chain Module"] = "Attacks have a 15% chance to hit a second enemy",
            ["Salvage Module"] = "Killing an enemy has a 10% chance to restore 1 HP",
            ["Execution Module"] = "Deal +30% damage to enemies below 30% HP",
            ["Armor-Piercing Module"] = "Ignore 15% enemy defense",
            ["Feedback Matrix"] = "Each crit grants +1% attack speed for 5s (stacks, max 15)",
            ["Propagation Matrix"] = "Chain hits deal 60% damage instead of 50%",
            ["Entropy Matrix"] = "Gain +2% damage every 10 seconds, lose 1% max HP every 10 seconds",
            ["Replication Matrix"] = "Every 8th attack fires an additional projectile",
            ["Conversion Matrix"] = "20% of overkill damage is converted into $",
            ["Emergency Override Protocol"] = "When HP reaches 0, become invulnerable for 2s (120s cooldown)",
            ["Recursive Fire Protocol"] = "Chain attacks can re-target enemies already hit",
            ["Kill Directive Protocol"] = "Each enemy killed permanently increases damage by 0.15% (this run)",
            ["Temporal Lock Protocol"] = "Enemies hit are slowed by 35% for 1.5s",
            ["Aggression Loop Protocol"] = "Each kill reduces attack cooldown by 0.05s for 3s (stacks)",
            ["Perpetual Kernel"] = "Buffs no longer expire, but decay at 50% effectiveness over time",
            ["Singularity Kernel"] = "Enemy spawn rate increases by 25%, rewards increase by 40%",
            ["Core Rewrite Kernel"] = "Crit chance is converted into crit damage at 200% efficiency",
            ["Autonomous Kernel"] = "The tower continues firing while stunned, frozen, or disabled",
            ["Admin Kernel"] = "Protocol effects trigger twice, incoming damage is increased by 60%"
        };

        public void Update(float dt, bool triggerMoneyFlash, bool triggerHealthFlash, RunContext context)
        {
            if (triggerMoneyFlash)
            {
                _moneyFlashTimer = 0.25f;
                _moneyShakeTimer = 0.2f;
                _moneyShakePhase = 0.0f;
            }

            if (_moneyFlashTimer > 0.0f)
            {
                _moneyFlashTimer -= dt;
            }

            if (_moneyShakeTimer > 0.0f)
            {
                _moneyShakeTimer -= dt;
                _moneyShakePhase += dt * 40.0f;
            }

            if (triggerHealthFlash)
            {
                _healthShakeTimer = 0.2f;
                _healthShakePhase = 0.0f;
            }

            if (_healthShakeTimer > 0.0f)
            {
                _healthShakeTimer -= dt;
                _healthShakePhase += dt * 40.0f;
            }

            _uiPulseSeconds += dt;

            var stats = context.World.PlayerTower.Stats;
            float targetXp = stats.ExperienceToLevel <= 0 ? 0.0f : (float)stats.Experience / stats.ExperienceToLevel;
            float smooth = 1.0f - (float)System.Math.Exp(-10.0f * dt);
            _xpDisplayRatio += (targetXp - _xpDisplayRatio) * smooth;
        }

        public void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, Texture2D pixel, RunContext context, bool showStatsPanel)
        {
            var viewport = graphicsDevice.Viewport;
            int padding = 12 * UiScale;

            var stats = context.World.PlayerTower.Stats;
            float healthRatio = stats.MaxHealth <= 0.0f ? 0.0f : stats.CurrentHealth / stats.MaxHealth;
            float xpRatio = System.Math.Clamp(_xpDisplayRatio, 0.0f, 1.0f);

            int barWidth = 220 * UiScale;
            int barHeight = 18 * UiScale;
            int bottomY = viewport.Height - padding - barHeight;
            int totalWidth = barWidth * 2 + 16;
            int startX = (viewport.Width - totalWidth) / 2;
            var baseHpRect = new Rectangle(startX, bottomY, barWidth, barHeight);
            var xpRect = new Rectangle(baseHpRect.Right + 16 * UiScale, bottomY, barWidth, barHeight);
            var shieldRect = new Rectangle(baseHpRect.X, bottomY - barHeight - 6 * UiScale, barWidth, barHeight - 4 * UiScale);
            var hpRect = baseHpRect;
            if (_healthShakeTimer > 0.0f)
            {
                int shake = (int)(System.Math.Sin(_healthShakePhase * 2.2f) * 2.0f * UiScale);
                hpRect.Offset(shake, 0);
            }

            DrawPanel(spriteBatch, pixel, xpRect, new Color(40, 20, 60), Color.White);
            int xpFill = (int)(barWidth * Math.Clamp(xpRatio, 0.0f, 1.0f));
            if (xpFill > 0)
            {
                var fill = new Rectangle(xpRect.X, xpRect.Y, xpFill, xpRect.Height);
                spriteBatch.Draw(pixel, fill, Color.MediumPurple);
            }

            DrawPanel(spriteBatch, pixel, hpRect, Color.DarkRed, Color.White);
            float maxHealth = stats.MaxHealth <= 0.0f ? 1.0f : stats.MaxHealth;
            float normalHealth = Math.Clamp(stats.CurrentHealth, 0.0f, maxHealth);
            float overHealth = Math.Max(0.0f, stats.CurrentHealth - maxHealth);
            int normalFill = (int)(barWidth * (normalHealth / maxHealth));
            int overFill = (int)(barWidth * (overHealth / maxHealth));
            if (overFill > 0)
            {
                normalFill = Math.Max(0, barWidth - overFill);
            }
            if (normalFill > 0)
            {
                var fill = new Rectangle(hpRect.X, hpRect.Y, normalFill, hpRect.Height);
                spriteBatch.Draw(pixel, fill, Color.LimeGreen);
            }
            if (overFill > 0)
            {
                var fill = new Rectangle(hpRect.X + normalFill, hpRect.Y, Math.Min(overFill, barWidth - normalFill), hpRect.Height);
                spriteBatch.Draw(pixel, fill, Color.Orange);
            }

            if (stats.HasLattice && stats.ShieldMax > 0.0f)
            {
                bool shieldEmpty = stats.ShieldCurrent <= 0.01f;
                float pulse = 0.5f + 0.5f * (float)System.Math.Sin(_uiPulseSeconds * 6.0f);
                Color shieldBorder = shieldEmpty
                    ? Color.Lerp(new Color(60, 0, 0), Color.Red, 0.4f + 0.4f * pulse)
                    : Color.CornflowerBlue;
                Color shieldPanelFill = shieldEmpty ? new Color(30, 0, 0) : new Color(10, 20, 40);
                DrawPanel(spriteBatch, pixel, shieldRect, shieldPanelFill, shieldBorder);
                float shieldRatio = Math.Clamp(stats.ShieldCurrent / stats.ShieldMax, 0.0f, 1.0f);
                int shieldFill = (int)(shieldRect.Width * shieldRatio);
                if (shieldFill > 0)
                {
                    var fill = new Rectangle(shieldRect.X, shieldRect.Y, shieldFill, shieldRect.Height);
                    spriteBatch.Draw(pixel, fill, Color.CornflowerBlue);
                }
                TextRenderer.DrawText(spriteBatch, pixel, $"SHIELD {(int)stats.ShieldCurrent}", new Vector2(shieldRect.X + 6 * UiScale, shieldRect.Y - 4 * UiScale), Color.LightSkyBlue, 2 * UiScale);
            }

            TextRenderer.DrawText(spriteBatch, pixel, $"HP {(int)stats.CurrentHealth}/{(int)stats.MaxHealth}", new Vector2(hpRect.X + 6 * UiScale, hpRect.Y - 4 * UiScale), Color.White, 2 * UiScale);
            TextRenderer.DrawText(spriteBatch, pixel, $"LEVEL {stats.Level}", new Vector2(xpRect.X + 6 * UiScale, xpRect.Y - 24 * UiScale), Color.White, 2 * UiScale);
            TextRenderer.DrawText(spriteBatch, pixel, $"XP {stats.Experience}/{stats.ExperienceToLevel}", new Vector2(xpRect.X + 6 * UiScale, xpRect.Y - 4 * UiScale), Color.White, 2 * UiScale);

            string moneyText = $"$ {context.State.Currency}";
            Vector2 moneySize = TextRenderer.MeasureText(moneyText, 2 * UiScale);
            var moneyPos = new Vector2(viewport.Width - padding - moneySize.X, viewport.Height - padding - moneySize.Y);
            if (_moneyShakeTimer > 0.0f)
            {
                float amp = 2.0f * UiScale;
                float shakeX = (float)System.Math.Sin(_moneyShakePhase * 2.1f) * amp;
                float shakeY = (float)System.Math.Cos(_moneyShakePhase * 2.8f) * amp;
                moneyPos += new Vector2(shakeX, shakeY);
            }
            Color moneyColor = _moneyFlashTimer > 0.0f ? Color.Yellow : Color.Gold;
            TextRenderer.DrawText(spriteBatch, pixel, moneyText, moneyPos, moneyColor, 2 * UiScale);

            var inventoryRect = DrawInventory(spriteBatch, pixel, viewport, stats);
            if (showStatsPanel)
            {
                DrawStatsPanel(spriteBatch, pixel, inventoryRect, stats);
            }
        }

        public Vector2 GetMoneyAnchor(GraphicsDevice graphicsDevice, RunContext context)
        {
            var viewport = graphicsDevice.Viewport;
            int padding = 12 * UiScale;
            string moneyText = $"$ {context.State.Currency}";
            Vector2 moneySize = TextRenderer.MeasureText(moneyText, 2 * UiScale);
            return new Vector2(viewport.Width - padding - moneySize.X + 4, viewport.Height - padding - moneySize.Y + 4);
        }

        private Rectangle DrawInventory(SpriteBatch spriteBatch, Texture2D pixel, Viewport viewport, Game.Entities.Player.PlayerStats stats)
        {
            int width = 200 * UiScale;
            int padding = 12 * UiScale;
            int x = viewport.Width - width - padding;
            int y = padding;
            int height = 180 * UiScale;
            var rect = new Rectangle(x, y, width, height);
            DrawPanel(spriteBatch, pixel, rect, new Color(15, 15, 15), Color.White);

            bool hasAny = stats.Nodes.Count > 0 || stats.Modules.Count > 0 || stats.Matrices.Count > 0 || stats.Protocols.Count > 0 || stats.Kernels.Count > 0;
            if (!hasAny)
            {
                DrawDiagonalPattern(spriteBatch, pixel, rect, new Color(40, 40, 40), 8 * UiScale);
                return rect;
            }

            var mouse = Mouse.GetState();
            int cursorX = rect.X + 8 * UiScale;
            int cursorY = rect.Y + 8 * UiScale;
            int maxWidth = rect.Width - 16 * UiScale;
            var hoverItem = default(InventoryItem);
            bool hasHover = false;

            cursorY = DrawUpgradeGroup("NODES", Color.LimeGreen, stats.Nodes, cursorX, cursorY, maxWidth, spriteBatch, pixel, ref hoverItem, ref hasHover);
            cursorY += 6 * UiScale;
            cursorY = DrawUpgradeGroup("MODULES", Color.LightSkyBlue, stats.Modules, cursorX, cursorY, maxWidth, spriteBatch, pixel, ref hoverItem, ref hasHover);
            cursorY += 6 * UiScale;
            cursorY = DrawUpgradeGroup("MATRICES", new Color(170, 90, 255), stats.Matrices, cursorX, cursorY, maxWidth, spriteBatch, pixel, ref hoverItem, ref hasHover);
            cursorY += 6 * UiScale;
            cursorY = DrawUpgradeGroup("PROTOCOLS", Color.Red, stats.Protocols, cursorX, cursorY, maxWidth, spriteBatch, pixel, ref hoverItem, ref hasHover);
            cursorY += 6 * UiScale;
            DrawUpgradeGroup("KERNELS", new Color(255, 200, 50), stats.Kernels, cursorX, cursorY, maxWidth, spriteBatch, pixel, ref hoverItem, ref hasHover);

            if (hasHover)
            {
                DrawTooltip(spriteBatch, pixel, hoverItem, mouse.Position);
            }

            return rect;
        }

        private int DrawUpgradeGroup(string title, Color titleColor, System.Collections.Generic.Dictionary<string, int> entries, int x, int y, int maxWidth, SpriteBatch spriteBatch, Texture2D pixel, ref InventoryItem hoverItem, ref bool hasHover)
        {
            if (entries.Count == 0)
            {
                return y;
            }

            TextRenderer.DrawText(spriteBatch, pixel, title, new Vector2(x, y), titleColor, 2 * UiScale);
            y += 16 * UiScale;
            int shown = 0;
            foreach (var entry in entries)
            {
                if (shown >= 4)
                {
                    break;
                }

                string countText = entry.Value > 1 ? $"(x{entry.Value})" : string.Empty;
                string name = TruncateToFit(entry.Key, countText, maxWidth, InventoryScale);
                Vector2 namePos = new Vector2(x, y);
                TextRenderer.DrawText(spriteBatch, pixel, name, namePos, Color.White, InventoryScale);
                Vector2 nameSize = TextRenderer.MeasureText(name, InventoryScale);
                if (!string.IsNullOrEmpty(countText))
                {
                    TextRenderer.DrawText(spriteBatch, pixel, countText, new Vector2(namePos.X + nameSize.X + 6, y), titleColor, InventoryScale);
                }

                var rect = new Rectangle((int)namePos.X, (int)namePos.Y, (int)Math.Min(maxWidth, nameSize.X + 36), 10 * UiScale);
                var mouse = Mouse.GetState();
                if (!hasHover && rect.Contains(mouse.Position))
                {
                    hasHover = true;
                    hoverItem = new InventoryItem
                    {
                        Rect = rect,
                        Name = entry.Key,
                        Description = UpgradeDescriptions.TryGetValue(entry.Key, out var desc) ? desc : string.Empty,
                        CountColor = titleColor,
                        Count = entry.Value
                    };
                }

                y += 14 * UiScale;
                shown++;
            }

            return y;
        }

        private void DrawTooltip(SpriteBatch spriteBatch, Texture2D pixel, InventoryItem item, Point mousePos)
        {
            if (string.IsNullOrEmpty(item.Description))
            {
                return;
            }

            string[] lines = WrapText(item.Description, 160 * UiScale, TooltipScale);
            float maxWidth = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                maxWidth = Math.Max(maxWidth, TextRenderer.MeasureText(lines[i], TooltipScale).X);
            }

            int padding = 6 * UiScale;
            int width = (int)maxWidth + padding * 2;
            int height = lines.Length * 8 * TooltipScale + padding * 2;
            int x = mousePos.X + 16;
            int y = mousePos.Y + 12;
            var rect = new Rectangle(x, y, width, height);
            DrawPanel(spriteBatch, pixel, rect, new Color(10, 10, 10), Color.White);

            int cursorX = rect.X + padding;
            int cursorY = rect.Y + padding;
            for (int i = 0; i < lines.Length; i++)
            {
                TextRenderer.DrawText(spriteBatch, pixel, lines[i], new Vector2(cursorX, cursorY), Color.White, TooltipScale);
                cursorY += 8 * TooltipScale;
            }
        }

        private string[] WrapText(string text, float maxWidth, int scale)
        {
            var words = text.Split(' ');
            var lines = new System.Collections.Generic.List<string>();
            string current = string.Empty;
            for (int i = 0; i < words.Length; i++)
            {
                string next = string.IsNullOrEmpty(current) ? words[i] : $"{current} {words[i]}";
                if (TextRenderer.MeasureText(next, scale).X > maxWidth && !string.IsNullOrEmpty(current))
                {
                    lines.Add(current);
                    current = words[i];
                }
                else
                {
                    current = next;
                }
            }

            if (!string.IsNullOrEmpty(current))
            {
                lines.Add(current);
            }

            return lines.ToArray();
        }

        private void DrawDiagonalPattern(SpriteBatch spriteBatch, Texture2D pixel, Rectangle rect, Color color, int spacing)
        {
            int start = rect.X - rect.Height;
            int end = rect.Right;
            for (int x = start; x < end; x += spacing)
            {
                var from = new Vector2(x, rect.Y);
                var to = new Vector2(x + rect.Height, rect.Bottom);
                DrawLine(spriteBatch, pixel, from, to, 1, color);
            }
        }

        private void DrawLine(SpriteBatch spriteBatch, Texture2D pixel, Vector2 start, Vector2 end, int thickness, Color color)
        {
            var edge = end - start;
            float angle = (float)Math.Atan2(edge.Y, edge.X);
            float length = edge.Length();
            var rect = new Rectangle((int)start.X, (int)start.Y, (int)length, thickness);
            spriteBatch.Draw(pixel, rect, null, color, angle, Vector2.Zero, SpriteEffects.None, 0);
        }

        private void DrawStatsPanel(SpriteBatch spriteBatch, Texture2D pixel, Rectangle anchorRect, Game.Entities.Player.PlayerStats stats)
        {
            int padding = 8 * UiScale;
            int width = anchorRect.Width;
            int lineHeight = 14 * UiScale;
            string[] lines =
            {
                $"DAMAGE: {stats.Damage:0.##}",
                $"DEFENSE: {stats.Defense:0.##}",
                $"ATTACK SPEED: {stats.FireRate:0.##}",
                $"CRIT CHANCE: {stats.CritChance:P0}",
                $"CRIT DAMAGE: {stats.CritRatio:0.##}X",
                $"RANGE: {stats.Range:0.##}"
            };

            int height = (lines.Length + 2) * lineHeight + padding;
            int x = anchorRect.X;
            int y = anchorRect.Bottom + 8 * UiScale;
            var rect = new Rectangle(x, y, width, height);
            DrawPanel(spriteBatch, pixel, rect, new Color(12, 12, 12), Color.White);

            int cursorX = rect.X + padding;
            int cursorY = rect.Y + padding;
            TextRenderer.DrawText(spriteBatch, pixel, "STATS", new Vector2(cursorX, cursorY), Color.White, 2 * UiScale);
            cursorY += lineHeight;
            for (int i = 0; i < lines.Length; i++)
            {
                TextRenderer.DrawText(spriteBatch, pixel, lines[i], new Vector2(cursorX, cursorY), Color.White, 2 * UiScale);
                cursorY += lineHeight;
            }
        }

        private static string TruncateToFit(string name, string count, float maxWidth, int scale)
        {
            float countWidth = TextRenderer.MeasureText(count, scale).X;
            float allowed = maxWidth - countWidth - 6;
            if (allowed <= 0)
            {
                return string.Empty;
            }

            string current = name;
            while (current.Length > 0 && TextRenderer.MeasureText(current, scale).X > allowed)
            {
                current = current.Substring(0, current.Length - 1);
            }

            if (current.Length < name.Length && current.Length > 0)
            {
                current = current.Substring(0, Math.Max(1, current.Length - 1)) + ".";
            }

            return current;
        }

        private static void DrawPanel(SpriteBatch spriteBatch, Texture2D pixel, Rectangle rect, Color fill, Color border)
        {
            spriteBatch.Draw(pixel, rect, fill);
            DrawRectOutline(spriteBatch, pixel, rect, border);
        }

        private static void DrawRectOutline(SpriteBatch spriteBatch, Texture2D pixel, Rectangle rect, Color color)
        {
            spriteBatch.Draw(pixel, new Rectangle(rect.X, rect.Y, rect.Width, 1), color);
            spriteBatch.Draw(pixel, new Rectangle(rect.X, rect.Bottom - 1, rect.Width, 1), color);
            spriteBatch.Draw(pixel, new Rectangle(rect.X, rect.Y, 1, rect.Height), color);
            spriteBatch.Draw(pixel, new Rectangle(rect.Right - 1, rect.Y, 1, rect.Height), color);
        }
    }
}
