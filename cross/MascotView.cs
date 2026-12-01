using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Threading;

namespace AgyPet
{
    // Avalonia port of Mascot.cs sharing 100% of MascotCore pixel art, moods, leg-hop dance,
    // working/idle multi-press wince, cursor-following Idle gaze, and dynamic 2..8 session orbs.
    public class MascotView : Canvas
    {
        public const string ClassicSkin = MascotCore.ClassicSkin;
        public const string DarkSkin = MascotCore.DarkSkin;
        public const string LightSkin = MascotCore.LightSkin;
        public const string GeminiSkin = MascotCore.GeminiSkin;

        static readonly IBrush EyeDark = PetTheme.FrozenRgb(0x0B, 0x12, 0x20);
        static readonly IBrush EyeWhite = PetTheme.FrozenRgb(0xF8, 0xFA, 0xFC);
        static readonly IBrush EyeSoftSilver = PetTheme.FrozenRgb(0xCB, 0xD5, 0xE1);
        static readonly IBrush LightPaper = PetTheme.FrozenRgb(0xE2, 0xE8, 0xF0);
        static readonly IBrush Cloud = PetTheme.FrozenRgb(0xE2, 0xE8, 0xF0);
        static readonly IBrush CloudDim = PetTheme.FrozenRgb(0x64, 0x74, 0x8B);
        static readonly IBrush Steel = PetTheme.FrozenRgb(0x94, 0xA3, 0xB8);
        static readonly IBrush SteelDark = PetTheme.FrozenRgb(0x3F, 0x4A, 0x5C);
        static readonly IBrush DarkCase = PetTheme.FrozenRgb(0x27, 0x27, 0x2A);
        static readonly IBrush DarkScreen = PetTheme.FrozenRgb(0x18, 0x18, 0x1B);
        static readonly IBrush ScreenGlow = PetTheme.FrozenRgb(0xE2, 0xE8, 0xF0);
        static readonly IBrush GlassLit = PetTheme.FrozenRgb(0x38, 0xBD, 0xF8);
        static readonly IBrush Spark = PetTheme.FrozenRgb(0xFF, 0xD2, 0x4A);
        static readonly IBrush SparkHot = PetTheme.FrozenRgb(0xFF, 0xF6, 0xD6);
        static readonly IBrush Amber = PetTheme.FrozenRgb(0xF5, 0x9E, 0x0B);
        static readonly IBrush Blue = PetTheme.FrozenRgb(0x38, 0xBD, 0xF8);
        static readonly IBrush Paper = PetTheme.FrozenRgb(0x0F, 0x17, 0x2A);

        static readonly IBrush AgyBlueBrush = PetTheme.FrozenRgb(MascotCore.AgyBlueCore.R, MascotCore.AgyBlueCore.G, MascotCore.AgyBlueCore.B);
        static readonly IBrush AgyTealBrush = PetTheme.FrozenRgb(MascotCore.AgyTeal.R, MascotCore.AgyTeal.G, MascotCore.AgyTeal.B);
        static readonly IBrush AgyGoldBrush = PetTheme.FrozenRgb(MascotCore.AgyGold.R, MascotCore.AgyGold.G, MascotCore.AgyGold.B);
        static readonly IBrush AgyCoralBrush = PetTheme.FrozenRgb(MascotCore.AgyCoral.R, MascotCore.AgyCoral.G, MascotCore.AgyCoral.B);
        static readonly IBrush AgyEmeraldBrush = PetTheme.FrozenRgb(MascotCore.AgyLime.R, MascotCore.AgyLime.G, MascotCore.AgyLime.B);
        static readonly IBrush AgyVioletBrush = PetTheme.FrozenRgb(MascotCore.AgyViolet.R, MascotCore.AgyViolet.G, MascotCore.AgyViolet.B);
        static readonly IBrush AgyOrbitDim = PetTheme.FrozenRgb(0x94, 0xA3, 0xB8);
        static readonly IBrush AgyShadowBrush = PetTheme.FrozenArgb(0x88, 0x07, 0x07, 0x09);
        static readonly IBrush LightShadowBrush = PetTheme.FrozenArgb(0x66, 0xF4, 0xF4, 0xF5);
        static readonly IBrush ErrorRedBrush = PetTheme.FrozenRgb(0xEF, 0x44, 0x44);
        static readonly IBrush MonoBright = PetTheme.FrozenRgb(0xF4, 0xF4, 0xF5);
        static readonly IBrush MonoMid = PetTheme.FrozenRgb(0xA1, 0xA1, 0xAA);
        static readonly IBrush MonoDim = PetTheme.FrozenRgb(0x52, 0x52, 0x5B);
        static readonly IBrush LightMonoBright = PetTheme.FrozenRgb(0x0B, 0x0B, 0x0A);
        static readonly IBrush LightMonoMid = PetTheme.FrozenRgb(0x5E, 0x5E, 0x55);
        static readonly IBrush LightMonoDim = PetTheme.FrozenRgb(0xAD, 0xAD, 0xA4);
        static readonly IBrush LightCase = PetTheme.FrozenRgb(0xD8, 0xD8, 0xD5);
        static readonly IBrush LightScreen = PetTheme.FrozenRgb(0xE7, 0xE7, 0xE4);

        IBrush InkBright { get { return IsLight ? LightMonoBright : MonoBright; } }
        IBrush InkMid { get { return IsLight ? LightMonoMid : MonoMid; } }
        IBrush InkDim { get { return IsLight ? LightMonoDim : MonoDim; } }
        IBrush MonoCaseBrush { get { return IsLight ? LightCase : DarkCase; } }
        IBrush MonoScreenBrush { get { return IsLight ? LightScreen : DarkScreen; } }
        bool IsMono { get { return IsDark || IsLight; } }

        readonly double px;
        readonly Canvas sprite = new Canvas();
        readonly Canvas archNormalLayer = new Canvas();
        readonly Canvas archDanceLeftLayer = new Canvas();
        readonly Canvas archDanceRightLayer = new Canvas();
        readonly Canvas archCompactLayer = new Canvas();
        readonly Canvas gear = new Canvas();
        readonly Canvas air = new Canvas();
        readonly DispatcherTimer timer;
        readonly Random rnd = new Random();
        readonly ScaleTransform visualScaleTransform = new ScaleTransform(1.0, 1.0);
        readonly ScaleTransform recoilTransform = new ScaleTransform(1.0, 1.0);

        int tick, blinkAt, blinkLeft, glanceAt, glance;
        int hurtTicks, pressTicks, danceTicks, clickStreak;
        DateTime lastClickUtc = DateTime.MinValue;
        MascotMood lastClickMood = MascotMood.Idle;
        double lookX, lookY, lookTargetX, lookTargetY;
        double transitionScaleX = 1.0, transitionScaleY = 1.0;
        int activeSessionCount = 3;
        bool showHeadphones;
        bool isPlayingMusic;

        public MascotMood Mood { get; set; }
        public QuotaLimitScope LimitScope { get; set; }
        public bool IsLowUsage { get; set; }
        public int ActiveSessionCount
        {
            get { return activeSessionCount; }
            set { activeSessionCount = value; }
        }
        public bool ShowHeadphones
        {
            get { return showHeadphones; }
            set { showHeadphones = value; }
        }
        public bool IsPlayingMusic
        {
            get { return isPlayingMusic; }
            set { isPlayingMusic = value; }
        }
        public string SkinName { get; private set; }
        public bool IsHurt { get { return hurtTicks > 0; } }
        public bool IsPressed { get { return pressTicks > 0; } }
        public bool IsDancing { get { return danceTicks > 0; } }
        internal Canvas GearLayer { get { return gear; } }
        internal Canvas AirLayer { get { return air; } }
        internal Canvas SpriteLayer { get { return sprite; } }
        internal ScaleTransform RecoilTransform { get { return recoilTransform; } }
        bool IsDark { get { return SkinName == DarkSkin; } }
        bool IsLight { get { return SkinName == LightSkin; } }
        bool IsGemini { get { return SkinName == GeminiSkin; } }

        public MascotView(double pixelSize, string skin = ClassicSkin)
        {
            px = pixelSize;
            SkinName = MascotCore.NormalizeSkin(skin);
            ClipToBounds = false;
            RenderTransformOrigin = new RelativePoint(5.5 * px, 9.0 * px, RelativeUnit.Absolute);
            RenderTransform = visualScaleTransform;
            sprite.RenderTransformOrigin = new RelativePoint(5.5 * px, 9.0 * px, RelativeUnit.Absolute);
            sprite.RenderTransform = recoilTransform;
            air.IsHitTestVisible = false;
            Children.Add(sprite);
            Children.Add(air);

            BuildSprite();

            blinkAt = rnd.Next(25, 60);
            glanceAt = rnd.Next(40, 90);
            timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(80) };
            timer.Tick += (s, e) => Step();
            timer.Start();
            AttachedToVisualTree += (s, e) => { Step(); timer.Start(); };
            DetachedFromVisualTree += (s, e) => timer.Stop();
            Step();
        }

        public void SetSkin(string skin)
        {
            string next = MascotCore.NormalizeSkin(skin);
            if (next == SkinName) return;
            SkinName = next;
            BuildSprite();
            Step();
        }

        public void Poke()
        {
            if (Mood == MascotMood.Sleeping) return;
            pressTicks = 0;
            danceTicks = 0;
            hurtTicks = 8;
            Step(false);
        }

        public void Press()
        {
            if (Mood == MascotMood.Sleeping) return;
            hurtTicks = 0;
            pressTicks = 6;
            Step(false);
        }

        public void Dance()
        {
            if (Mood != MascotMood.Idle || hurtTicks > 0) return;
            pressTicks = 0;
            danceTicks = 24;
            Step(false);
        }

        public void CancelHurt()
        {
            hurtTicks = 0;
            pressTicks = 0;
            recoilTransform.ScaleX = transitionScaleX;
            recoilTransform.ScaleY = transitionScaleY;
        }

        public void SetVisualScale(double scale)
        {
            double s = Math.Max(0.35, Math.Min(3.0, scale));
            if (Math.Abs(visualScaleTransform.ScaleX - s) < 0.001) return;
            visualScaleTransform.ScaleX = s;
            visualScaleTransform.ScaleY = s;
        }

        public void SetTransitionScale(double sx, double sy)
        {
            if (Math.Abs(transitionScaleX - sx) < 0.002 && Math.Abs(transitionScaleY - sy) < 0.002) return;
            transitionScaleX = sx;
            transitionScaleY = sy;
            Step(false);
        }

        public void RegisterClick()
        {
            RegisterClickAt(DateTime.UtcNow);
        }

        internal void RegisterClickAt(DateTime nowUtc)
        {
            if (Mood == MascotMood.Sleeping)
            {
                clickStreak = 0;
                pressTicks = 0;
                hurtTicks = 0;
                danceTicks = 0;
                return;
            }
            if (lastClickUtc == DateTime.MinValue || (nowUtc - lastClickUtc).TotalSeconds > 1.1 || lastClickMood != Mood)
                clickStreak = 0;

            clickStreak++;
            lastClickUtc = nowUtc;
            lastClickMood = Mood;

            if (clickStreak >= 3)
            {
                clickStreak = 0;
                if (Mood == MascotMood.Idle)
                    Dance();
                else
                    Poke();
            }
            else
            {
                Press();
            }
        }

        public void SetLookOffset(double nx, double ny)
        {
            lookTargetX = Math.Max(-1.0, Math.Min(1.0, nx));
            lookTargetY = Math.Max(-1.0, Math.Min(1.0, ny));
        }

        public void Snap(int atTick)
        {
            tick = atTick;
            blinkLeft = 0;
            glance = 0;
            Step();
        }

        public void RefreshVisuals()
        {
            Step(false);
        }

        void BuildSprite()
        {
            Width = 11.0 * px;
            Height = 9.0 * px;
            RenderTransformOrigin = new RelativePoint(5.5 * px, 9.0 * px, RelativeUnit.Absolute);
            sprite.Width = Width;
            sprite.Height = Height;
            sprite.RenderTransformOrigin = new RelativePoint(5.5 * px, 9.0 * px, RelativeUnit.Absolute);

            sprite.Children.Clear();
            archNormalLayer.Children.Clear();
            archDanceLeftLayer.Children.Clear();
            archDanceRightLayer.Children.Clear();
            archCompactLayer.Children.Clear();
            gear.Children.Clear();
            air.Children.Clear();

            RenderPixelMask(archNormalLayer, IsGemini ? MascotCore.GeminiSparkleMask : MascotCore.AgyArchMask, false);
            RenderPixelMask(archDanceLeftLayer, IsGemini ? MascotCore.GeminiDanceLeftMask : MascotCore.AgyDanceLeftMask, false);
            RenderPixelMask(archDanceRightLayer, IsGemini ? MascotCore.GeminiDanceRightMask : MascotCore.AgyDanceRightMask, false);
            RenderPixelMask(archCompactLayer, IsGemini ? MascotCore.GeminiCompactMask : MascotCore.AgyCompactMask, true);
            archDanceLeftLayer.IsVisible = false;
            archDanceRightLayer.IsVisible = false;
            archCompactLayer.IsVisible = false;

            sprite.Children.Add(archNormalLayer);
            sprite.Children.Add(archDanceLeftLayer);
            sprite.Children.Add(archDanceRightLayer);
            sprite.Children.Add(archCompactLayer);
            sprite.Children.Add(gear);
        }

        void RenderPixelMask(Canvas layer, string[] mask, bool compact)
        {
            int rows = mask.Length;
            int cols = mask[0].Length;
            double originX = IsGemini ? 1.0 : 0.5;
            double cellW = (IsGemini ? 9.0 : 10.0) / cols;
            double cellH = 9.0 / rows;
            for (int r = 0; r < rows; r++)
            {
                string row = mask[r];
                for (int c = 0; c < cols; c++)
                {
                    if (row[c] != '#') continue;
                    double x = originX + c * cellW;
                    double y = r * cellH;
                    bool hasLeft = c > 0 && row[c - 1] == '#';
                    bool hasRight = c + 1 < cols && row[c + 1] == '#';
                    bool hasTop = r > 0 && mask[r - 1][c] == '#';
                    bool hasBottom = r + 1 < rows && mask[r + 1][c] == '#';

                    double u = cols > 1 ? c / (double)(cols - 1) : 0.5;
                    double v = rows > 1 ? r / (double)(rows - 1) : 0.5;
                    RgbColor col = IsDark
                        ? MascotCore.DarkArchPixel(u, v, compact, !hasTop, !hasLeft || !hasRight, !hasBottom)
                        : IsLight
                            ? MascotCore.LightArchPixel(u, v, compact, !hasTop, !hasLeft || !hasRight, !hasBottom)
                            : IsGemini
                                ? MascotCore.GeminiPixel(u, v, compact, !hasTop, !hasLeft || !hasRight, !hasBottom)
                                : MascotCore.OfficialArchPixel(u, v, compact, !hasTop, !hasBottom && v >= 0.44 && v <= 0.72 && u >= 0.30 && u <= 0.70);

                    double bleedX = hasRight ? Math.Min(0.03, cellW * 0.08) : 0.0;
                    double bleedY = hasBottom ? Math.Min(0.03, cellH * 0.08) : 0.0;
                    Dot(layer, PetTheme.FrozenRgb(col.R, col.G, col.B), x, y, cellW + bleedX, cellH + bleedY);
                }
            }
        }

        void Dot(Canvas layer, IBrush fill, double x, double y, double w = 1, double h = 1)
        {
            var r = new Rectangle { Fill = fill, Width = w * px, Height = h * px };
            SetLeft(r, x * px);
            SetTop(r, y * px);
            layer.Children.Add(r);
        }

        void Shape(Canvas layer, IBrush fill, double x, double y, params string[] rows)
        {
            for (int r = 0; r < rows.Length; r++)
                for (int c = 0; c < rows[r].Length; c++)
                    if (rows[r][c] == '#')
                        Dot(layer, fill, x + c, y + r);
        }

        IBrush BodyBrushAt(double x, double y)
        {
            var c = MascotCore.BodyRgbAt(SkinName, x, y);
            return PetTheme.FrozenRgb(c.R, c.G, c.B);
        }

        IBrush EyePrimary { get { return IsLight ? EyeDark : EyeWhite; } }
        IBrush EyePupil { get { return IsLight ? EyeWhite : EyeDark; } }
        IBrush EyeGlint { get { return EyePupil; } }
        IBrush ArmLeftUpper { get { return BodyBrushAt(2.0, 4.8); } }
        IBrush ArmLeftLower { get { return BodyBrushAt(2.0, 5.4); } }
        IBrush ArmRightUpper { get { return BodyBrushAt(9.0, 4.8); } }
        IBrush ArmRightLower { get { return BodyBrushAt(9.0, 5.4); } }

        public void Step(bool advanceTick = true)
        {
            if (advanceTick) tick++;
            gear.Children.Clear();
            air.Children.Clear();

            var mood = Mood;
            if (mood != MascotMood.Idle)
                danceTicks = 0;
            if (mood == MascotMood.Sleeping)
            {
                pressTicks = 0;
                hurtTicks = 0;
                clickStreak = 0;
            }
            bool hurt = mood != MascotMood.Sleeping && hurtTicks > 0;
            if (advanceTick && hurtTicks > 0) hurtTicks--;
            bool pressed = mood != MascotMood.Sleeping && pressTicks > 0 && !hurt;
            if (advanceTick && pressTicks > 0) pressTicks--;
            bool dancing = mood == MascotMood.Idle && danceTicks > 0 && !hurt;
            if (advanceTick && danceTicks > 0) danceTicks--;

            int hopStep = (tick / 3) % 4;
            double danceBob = dancing ? ((hopStep == 1 || hopStep == 3) ? -0.48 * px : -0.1 * px) : 0;
            double doneHop = mood == MascotMood.Done ? -Math.Round(Math.Abs(Math.Sin(tick * 0.45)) * 1.1) * px : 0;
            double lowDip = mood == MascotMood.LowUsage && (tick % 16 >= 8) ? 0.14 * px : 0;
            double baseBob = dancing ? danceBob : (doneHop != 0 ? doneHop : lowDip);
            bool wiggles = mood == MascotMood.Alert || mood == MascotMood.Question || mood == MascotMood.Error;

            double y = baseBob;
            SetTop(sprite, y);

            bool typing = mood == MascotMood.Working && tick % 90 < 72;
            double danceShift = dancing ? (hopStep == 0 ? -0.18 * px : hopStep == 2 ? 0.18 * px : 0) : 0;
            double errorShake = mood == MascotMood.Error && tick % 6 < 2 ? (tick % 2 == 0 ? -0.4 : 0.4) * px : 0;
            double x = hurt && hurtTicks >= 5 ? ((hurtTicks % 2 == 0 ? -0.26 : 0.26) * px)
                : mood == MascotMood.Error ? errorShake
                : (wiggles && tick % 12 < 4 ? (tick % 2 == 0 ? -px * 0.4 : px * 0.4) : danceShift);
            SetLeft(sprite, x);

            double moodSx = 1.0, moodSy = 1.0;
            if (hurt)
            {
                if (hurtTicks >= 6) { moodSx = 1.07; moodSy = 0.90; }
                else if (hurtTicks >= 4) { moodSx = 0.98; moodSy = 1.03; }
                else if (hurtTicks >= 2) { moodSx = 1.02; moodSy = 0.98; }
            }
            else if (pressed)
            {
                if (pressTicks >= 5) { moodSx = 1.07; moodSy = 0.89; }
                else if (pressTicks == 4) { moodSx = 0.97; moodSy = 1.05; }
                else if (pressTicks >= 2) { moodSx = 1.02; moodSy = 0.98; }
            }
            else if (mood == MascotMood.QuotaExhausted)
            {
                moodSx = 1.04;
                moodSy = 0.90;
            }
            double finalSx = moodSx * transitionScaleX;
            double finalSy = moodSy * transitionScaleY;
            if (Math.Abs(recoilTransform.ScaleX - finalSx) > 0.0005 || Math.Abs(recoilTransform.ScaleY - finalSy) > 0.0005)
            {
                recoilTransform.ScaleX = finalSx;
                recoilTransform.ScaleY = finalSy;
            }

            if (advanceTick)
            {
                if (--blinkAt <= 0) { blinkLeft = 2; blinkAt = rnd.Next(30, 70); }
                if (--glanceAt <= 0)
                {
                    glance = glance == 0 ? (rnd.Next(2) == 0 ? -1 : 1) : 0;
                    glanceAt = glance == 0 ? rnd.Next(40, 100) : rnd.Next(12, 25);
                }
            }
            bool closed = blinkLeft > 0;
            if (advanceTick && blinkLeft > 0) blinkLeft--;

            lookX += (lookTargetX - lookX) * 0.35;
            lookY += (lookTargetY - lookY) * 0.35;

            bool compact = mood == MascotMood.Sleeping;
            bool leftHop = !compact && dancing && hopStep == 0;
            bool rightHop = !compact && dancing && hopStep == 2;
            archCompactLayer.IsVisible = compact;
            archDanceLeftLayer.IsVisible = leftHop;
            archDanceRightLayer.IsVisible = rightHop;
            archNormalLayer.IsVisible = !compact && !leftHop && !rightHop;

            if (mood == MascotMood.Idle || mood == MascotMood.Listening || mood == MascotMood.Speaking ||
                mood == MascotMood.Searching || mood == MascotMood.Browsing || mood == MascotMood.Background)
            {
                if (dancing) DrawDanceArms(hopStep);
                else DrawRestingArms();
            }

            double gx = Math.Max(-1.0, Math.Min(1.0, lookX + glance * 0.22));
            double gy = Math.Max(-1.0, Math.Min(1.0, lookY));
            bool lowUsageFace = !hurt && IsLowUsage && mood != MascotMood.QuotaExhausted && mood != MascotMood.LowUsage;
            bool face = !hurt && !lowUsageFace;

            switch (mood)
            {
                case MascotMood.Idle:
                    if (face) DrawEyes(3.9, 3.2, 6.3, 3.2, closed, gx, gy);
                    if (dancing) DrawDanceNotes();
                    else DrawIdleSparkle();
                    break;
                case MascotMood.Sleeping:
                    if (face) DrawShutEyes(4.0, 4.3, 6.2, 4.3);
                    DrawZzz();
                    break;
                case MascotMood.Listening:
                    if (face) DrawEyes(3.9, 3.1, 6.3, 3.1, false, lookX * 0.65, lookY * 0.55);
                    DrawWaves();
                    break;
                case MascotMood.Thinking:
                    if (face) DrawThinkingEyes(Math.Sin(tick * 0.08) * 0.78, -0.72);
                    DrawThinkingArms();
                    DrawThoughtCloud();
                    break;
                case MascotMood.Speaking:
                    if (face) DrawSpeakingFace(closed, Math.Sin(tick * 0.14) * 0.5, -0.18 * Math.Abs(Math.Sin(tick * 0.09)));
                    else if (lowUsageFace) Dot(gear, EyePrimary, (tick % 4 < 2) ? 5.12 : 5.19, (tick % 4 < 2) ? 4.24 : 4.34, (tick % 4 < 2) ? 0.86 : 0.72, (tick % 4 < 2) ? 0.42 : 0.24);
                    DrawSpeechBubbles();
                    break;
                case MascotMood.Typing:
                    if (face) DrawEyes(3.9, 3.3, 6.3, 3.3, closed, Math.Sin(tick * 0.15) * 0.55, 0.35);
                    DrawTypingScene();
                    break;
                case MascotMood.Searching:
                    if (face) DrawEyes(3.9, 3.2, 6.3, 3.2, false, Math.Sin(tick * 0.14) * 0.9, -0.35);
                    DrawMagnifier();
                    break;
                case MascotMood.Reading:
                    double readSweep = -0.85 + ((tick % 16) / 15.0) * 1.7;
                    if (face) DrawEyes(3.9, 3.1, 6.3, 3.1, false, readSweep, 0.65, shortEyes: true);
                    DrawBook();
                    break;
                case MascotMood.Working:
                    if (face) DrawFocusedWorkingFace(-0.72 + Math.Sin(tick * 0.22) * 0.28, Math.Sin(tick * 0.11) * 0.45);
                    DrawLaptop(typing);
                    break;
                case MascotMood.Terminal:
                    if (face) DrawFocusedWorkingFace(-0.72 + Math.Sin(tick * 0.22) * 0.28, Math.Sin(tick * 0.11) * 0.45);
                    DrawTerminal();
                    break;
                case MascotMood.Browsing:
                    if (face) DrawEyes(3.9, 3.1, 6.3, 3.1, false, 0.25 + Math.Sin(tick * 0.16) * 0.65, -0.3 + Math.Cos(tick * 0.22) * 0.3);
                    DrawGlobe();
                    break;
                case MascotMood.Delegating:
                    if (face) DrawEyes(3.9, 3.1, 6.3, 3.1, false, 0.75 + Math.Sin(tick * 0.2) * 0.25, Math.Sin(tick * 0.15) * 0.25);
                    DrawDelegatingDispatch();
                    break;
                case MascotMood.Multitasking:
                    if (face) DrawEyes(3.9, 3.1, 6.3, 3.1, false, Math.Sin(tick * 0.32), -0.75 + Math.Cos(tick * 0.32) * 0.25);
                    DrawMultitaskingJuggle();
                    break;
                case MascotMood.Background:
                    if (face) DrawHappyEyes();
                    DrawBackgroundServer();
                    break;
                case MascotMood.Alert:
                    if (face) DrawStartledEyes(Math.Sin(tick * 0.65), Math.Cos(tick * 0.45) * 0.65);
                    DrawArmsUp();
                    DrawExclamation();
                    break;
                case MascotMood.Question:
                    if (face) DrawConfusedEyes(Math.Sin(tick * 0.12) * 0.7, -0.45 + Math.Cos(tick * 0.12) * 0.35);
                    DrawConfusedArms();
                    DrawQuestion();
                    break;
                case MascotMood.Done:
                    if (face) DrawHappyEyes();
                    DrawArmsUp();
                    Dot(air, IsLight ? LightShadowBrush : AgyShadowBrush, 2.5, 8.7, 6.0, 0.4);
                    DrawCelebrationConfetti();
                    break;
                case MascotMood.LowUsage:
                    DrawLowUsageScene(!hurt, gx, gy, closed);
                    break;
                case MascotMood.QuotaExhausted:
                    DrawQuotaExhaustedScene(!hurt);
                    break;
                case MascotMood.Error:
                    if (face) DrawErrorGlitchFace();
                    DrawArmsUp();
                    DrawErrorLightning();
                    break;
            }

            if (lowUsageFace)
            {
                double luGx = gx, luGy = gy;
                bool luClosed = false;
                switch (mood)
                {
                    case MascotMood.Idle: luClosed = closed; break;
                    case MascotMood.Listening: luGx = lookX * 0.65; luGy = lookY * 0.55; break;
                    case MascotMood.Thinking: luGx = Math.Sin(tick * 0.08) * 0.78; luGy = -0.72; break;
                    case MascotMood.Speaking: luGx = Math.Sin(tick * 0.14) * 0.5; luGy = -0.18 * Math.Abs(Math.Sin(tick * 0.09)); luClosed = closed; break;
                    case MascotMood.Typing: luGx = Math.Sin(tick * 0.15) * 0.55; luGy = 0.35; luClosed = closed; break;
                    case MascotMood.Searching: luGx = Math.Sin(tick * 0.14) * 0.9; luGy = -0.35; break;
                    case MascotMood.Reading: luGx = -0.85 + ((tick % 16) / 15.0) * 1.7; luGy = 0.65; break;
                    case MascotMood.Working:
                    case MascotMood.Terminal: luGx = -0.72 + Math.Sin(tick * 0.22) * 0.28; luGy = Math.Sin(tick * 0.11) * 0.45; break;
                    case MascotMood.Browsing: luGx = 0.25 + Math.Sin(tick * 0.16) * 0.65; luGy = -0.3 + Math.Cos(tick * 0.22) * 0.3; break;
                    case MascotMood.Delegating: luGx = 0.75 + Math.Sin(tick * 0.2) * 0.25; luGy = Math.Sin(tick * 0.15) * 0.25; break;
                    case MascotMood.Multitasking: luGx = Math.Sin(tick * 0.32); luGy = -0.75 + Math.Cos(tick * 0.32) * 0.25; break;
                    case MascotMood.Sleeping: luClosed = true; break;
                }
                DrawLowUsageFaceAndSweat(compact, mood == MascotMood.Working || mood == MascotMood.Terminal, mood != MascotMood.Speaking, luGx, luGy, luClosed);
            }

            if (showHeadphones && isPlayingMusic)
            {
                DrawHeadphones(compact);
                if (MascotCore.ShouldShowMusicNotes(mood, dancing))
                    DrawMusicNotes(compact);
            }

            if (hurt)
                DrawHurtOverlay(compact);
            else if (pressed)
                DrawPressSparkle();
        }

        void DrawRestingArms()
        {
            Dot(gear, ArmLeftUpper, 1.5, 4.8, 0.5, 1.0);
            Dot(gear, ArmLeftLower, 1.1, 5.4, 0.5, 0.5);
            Dot(gear, ArmRightUpper, 9.0, 4.8, 0.5, 1.0);
            Dot(gear, ArmRightLower, 9.4, 5.4, 0.5, 0.5);
        }

        void DrawDanceArms(int hopStep)
        {
            bool leftHigh = hopStep == 0 || hopStep == 3;
            Dot(gear, ArmLeftUpper, 1.4, leftHigh ? 4.2 : 4.9, 0.5, 1.0);
            Dot(gear, ArmLeftLower, 1.0, leftHigh ? 4.0 : 5.5, 0.5, 0.5);
            Dot(gear, ArmRightUpper, 9.1, !leftHigh ? 4.2 : 4.9, 0.5, 1.0);
            Dot(gear, ArmRightLower, 9.5, !leftHigh ? 4.0 : 5.5, 0.5, 0.5);
        }

        void DrawArmsUp()
        {
            Dot(gear, BodyBrushAt(2.0, 3.8), 1.1, 3.7, 0.5, 1.0);
            Dot(gear, BodyBrushAt(2.0, 4.4), 1.6, 4.4, 0.5, 0.7);
            Dot(gear, BodyBrushAt(9.0, 3.8), 9.4, 3.7, 0.5, 1.0);
            Dot(gear, BodyBrushAt(9.0, 4.4), 8.9, 4.4, 0.5, 0.7);
        }

        static double ClampUnit(double v) { return Math.Max(-1.0, Math.Min(1.0, v)); }

        void DrawPupilDot(double ex, double ey, double ew, double eh, double gx, double gy, double pSize, double padX, double padY, IBrush pupilBrush)
        {
            double tx = Math.Max(0.0, (ew - pSize) * 0.5 - padX);
            double ty = Math.Max(0.0, (eh - pSize) * 0.5 - padY);
            double pxOff = (ew - pSize) * 0.5 + ClampUnit(gx) * tx;
            double pyOff = (eh - pSize) * 0.5 + ClampUnit(gy) * ty;
            Dot(gear, pupilBrush, ex + pxOff, ey + pyOff, pSize, pSize);
        }

        double GeminiEyeShiftY { get { return IsGemini ? 0.55 : 0.0; } }

        void DrawEyes(double lx, double ly, double rx, double ry, bool closed, double gx = 0, double gy = 0, bool shortEyes = false)
        {
            if (closed) { DrawShutEyes(lx, ly + 0.36, rx, ry + 0.36); return; }
            ly += GeminiEyeShiftY;
            ry += GeminiEyeShiftY;
            const double ew = 0.80;
            double eh = shortEyes ? 0.49 : 0.82;
            double pSize = shortEyes ? 0.25 : 0.32;
            double padY = shortEyes ? 0.04 : 0.05;

            Dot(gear, EyePrimary, lx, ly, ew, eh);
            Dot(gear, EyePrimary, rx, ry, ew, eh);
            DrawPupilDot(lx, ly, ew, eh, gx, gy, pSize, 0.05, padY, EyePupil);
            DrawPupilDot(rx, ry, ew, eh, gx, gy, pSize, 0.05, padY, EyePupil);
        }

        void DrawHurtOverlay(bool compact)
        {
            double ey = compact ? 3.85 : 3.05;
            Dot(gear, EyePrimary, 3.65, ey, 0.4, 0.35);
            Dot(gear, EyePrimary, 4.05, ey + 0.32, 0.45, 0.35);
            Dot(gear, EyePrimary, 3.65, ey + 0.64, 0.4, 0.35);
            Dot(gear, EyePrimary, 6.75, ey, 0.4, 0.35);
            Dot(gear, EyePrimary, 6.3, ey + 0.32, 0.45, 0.35);
            Dot(gear, EyePrimary, 6.75, ey + 0.64, 0.4, 0.35);

            if (hurtTicks >= 4)
            {
                IBrush mark = IsMono ? InkBright : Amber;
                double ay = compact ? 0.0 : -1.9;
                Dot(air, mark, 5.2, ay, 0.6, 1.15);
                Dot(air, mark, 5.2, ay + 1.35, 0.6, 0.48);
            }
        }

        void DrawShutEyes(double lx, double ly, double rx, double ry)
        {
            ly += GeminiEyeShiftY;
            ry += GeminiEyeShiftY;
            Dot(gear, EyePrimary, lx, ly, 0.80, 0.32);
            Dot(gear, EyePrimary, rx, ry, 0.80, 0.32);
        }

        void DrawFocusedWorkingFace(double gx, double gy)
        {
            DrawEyes(3.65, 3.45, 5.95, 3.45, false, gx, gy, shortEyes: true);
        }

        void DrawHappyEyes()
        {
            double dy = GeminiEyeShiftY;
            Dot(gear, EyePrimary, 3.75, 3.4 + dy, 0.36, 0.36);
            Dot(gear, EyePrimary, 4.10, 3.04 + dy, 0.45, 0.36);
            Dot(gear, EyePrimary, 4.55, 3.4 + dy, 0.36, 0.36);
            Dot(gear, EyePrimary, 6.05, 3.4 + dy, 0.36, 0.36);
            Dot(gear, EyePrimary, 6.40, 3.04 + dy, 0.45, 0.36);
            Dot(gear, EyePrimary, 6.85, 3.4 + dy, 0.36, 0.36);
        }

        void DrawSpeakingFace(bool closed, double gx, double gy)
        {
            DrawEyes(3.9, 3.1, 6.3, 3.1, closed, gx, gy);
            bool wide = tick % 4 < 2;
            Dot(gear, EyePrimary, wide ? 5.12 : 5.19, wide ? 4.24 : 4.34, wide ? 0.86 : 0.72, wide ? 0.42 : 0.24);
        }

        void DrawErrorGlitchFace()
        {
            IBrush col = IsMono ? InkBright : EyeWhite;
            double dy = GeminiEyeShiftY;
            Dot(gear, col, 3.55, 2.95 + dy, 0.45, 0.35);
            Dot(gear, col, 4.0, 3.3 + dy, 0.45, 0.35);
            Dot(gear, col, 3.55, 3.65 + dy, 0.45, 0.35);
            Dot(gear, col, 6.85, 2.95 + dy, 0.45, 0.35);
            Dot(gear, col, 6.4, 3.3 + dy, 0.45, 0.35);
            Dot(gear, col, 6.85, 3.65 + dy, 0.45, 0.35);
        }

        void DrawThinkingEyes(double gx, double gy)
        {
            double dy = GeminiEyeShiftY;
            Dot(gear, EyePrimary, 3.95, 2.80 + dy, 0.78, 0.54);
            Dot(gear, EyePrimary, 6.25, 2.80 + dy, 0.78, 0.76);
            DrawPupilDot(3.95, 2.80 + dy, 0.78, 0.54, gx, gy, 0.27, 0.05, 0.04, EyePupil);
            DrawPupilDot(6.25, 2.80 + dy, 0.78, 0.76, gx, gy, 0.30, 0.05, 0.05, EyePupil);
        }

        void DrawThinkingArms()
        {
            Dot(gear, ArmLeftUpper, 1.5, 4.8, 0.5, 1.0);
            Dot(gear, ArmLeftLower, 1.1, 5.4, 0.5, 0.5);
            Dot(gear, BodyBrushAt(8.5, 4.6), 8.6, 4.6, 0.55, 0.85);
            Dot(gear, BodyBrushAt(8.5, 4.2), 7.6, 4.2, 1.05, 0.5);
        }

        void DrawStartledEyes(double gx, double gy)
        {
            Dot(gear, EyePrimary, 3.65, 2.95, 1.12, 1.12);
            Dot(gear, EyePrimary, 6.12, 2.95, 1.12, 1.12);
            DrawPupilDot(3.65, 2.95, 1.12, 1.12, gx, gy, 0.48, 0.07, 0.07, EyePupil);
            DrawPupilDot(6.12, 2.95, 1.12, 1.12, gx, gy, 0.48, 0.07, 0.07, EyePupil);
        }

        void DrawConfusedEyes(double gx, double gy)
        {
            Dot(gear, EyePrimary, 3.75, 3.22, 0.78, 0.78);
            DrawPupilDot(3.75, 3.22, 0.78, 0.78, gx, gy, 0.30, 0.05, 0.05, EyePupil);
            Dot(gear, EyePrimary, 6.02, 2.86, 1.24, 1.24);
            DrawPupilDot(6.02, 2.86, 1.24, 1.24, gx, gy, 0.48, 0.09, 0.09, EyePupil);
        }

        void DrawConfusedArms()
        {
            Dot(gear, ArmLeftLower, 1.5, 4.8, 0.5, 0.5);
            Dot(gear, ArmLeftUpper, 1.1, 5.3, 0.5, 0.5);
            Dot(gear, ArmLeftLower, 1.5, 5.8, 0.5, 0.5);
            Dot(gear, BodyBrushAt(9.0, 4.7), 9.0, 4.7, 0.5, 0.6);
            Dot(gear, BodyBrushAt(9.0, 3.7), 9.5, 3.7, 0.5, 1.1);
            Dot(gear, BodyBrushAt(9.0, 3.3), 8.8, 3.3, 0.7, 0.5);
        }

        void DrawIdleSparkle()
        {
            int phase = tick % 24;
            if (phase >= 18) return;
            double sx = 8.9, sy = 1.3;
            IBrush core = IsMono ? InkBright : (phase < 8 ? SparkHot : EyeWhite);
            IBrush rays = IsMono ? InkMid : Cloud;
            Dot(air, core, sx, sy, 0.5, 0.5);
            if (phase < 12)
            {
                Dot(air, rays, sx - 0.5, sy, 0.5, 0.5);
                Dot(air, rays, sx + 0.5, sy, 0.5, 0.5);
                Dot(air, rays, sx, sy - 0.5, 0.5, 0.5);
                Dot(air, rays, sx, sy + 0.5, 0.5, 0.5);
            }
        }

        void DrawThoughtCloud()
        {
            int pulse = tick / 3 % 3;
            IBrush cloudBg = IsMono ? MonoCaseBrush : Paper;
            IBrush cloudRim = IsMono ? InkMid : AgyBlueBrush;
            Dot(air, cloudRim, 8.4, 0.6, 0.5, 0.5);
            Dot(air, cloudRim, 9.1, -0.2, 0.75, 0.75);
            Dot(air, cloudRim, 8.7, -2.6, 4.8, 2.2);
            Dot(air, cloudBg, 9.1, -2.25, 4.0, 1.5);

            IBrush[] sparks = IsMono
                ? new[] { InkBright, InkMid, InkBright }
                : new[] { AgyGoldBrush, AgyEmeraldBrush, GlassLit };
            for (int d = 0; d < 3; d++)
            {
                bool lit = d == pulse;
                Dot(air, lit ? sparks[d] : (IsMono ? InkDim : CloudDim), 9.6 + d * 1.15, lit ? -1.85 : -1.65, 0.7, 0.7);
            }
        }

        void DrawCelebrationConfetti()
        {
            double liftA = tick % 8 < 4 ? -0.25 : 0.15;
            double liftB = tick % 8 < 4 ? 0.15 : -0.25;
            IBrush c1 = IsMono ? InkBright : AgyCoralBrush;
            IBrush c2 = IsMono ? InkMid : AgyEmeraldBrush;
            IBrush c3 = IsMono ? InkBright : AgyGoldBrush;
            IBrush c4 = IsMono ? InkMid : GlassLit;
            IBrush c5 = IsMono ? InkDim : AgyBlueBrush;

            Dot(air, c1, 0.2, 1.2 + liftA, 0.45, 0.85);
            Dot(air, c1, 0.65, 1.6 + liftA, 0.45, 0.45);
            Dot(air, c2, 1.3, -0.7 + liftB, 1.0, 0.36);
            Dot(air, c2, 1.6, -1.0 + liftB, 0.36, 1.0);
            Dot(air, c3, 3.1, -1.4 + liftA, 0.45, 0.45);
            Dot(air, c3, 3.55, -1.0 + liftA, 0.45, 0.45);
            Dot(air, c4, 5.4, -1.6 + liftB, 0.55, 0.55);
            Dot(air, c5, 7.2, -1.1 + liftB, 0.45, 0.45);
            Dot(air, c5, 7.65, -1.5 + liftB, 0.45, 0.45);
            Dot(air, c3, 8.7, -0.6 + liftA, 0.9, 0.36);
            Dot(air, c3, 9.0, -0.9 + liftA, 0.36, 0.9);
            Dot(air, c1, 9.9, 0.8 + liftB, 0.45, 0.8);
            Dot(air, c1, 10.3, 1.2 + liftB, 0.45, 0.45);
        }

        void DrawLaptop(bool typing)
        {
            double ox = -4.2;
            Dot(air, IsMono ? InkMid : Steel, ox, 1.8, 5.2, 6.2);
            Dot(air, IsMono ? MonoScreenBrush : ScreenGlow, ox + 0.85, 2.5, 3.5, 4.5);
            Dot(air, IsMono ? MonoCaseBrush : SteelDark, ox, 8.0, 6.4, 0.9);

            int written = tick / 5;
            IBrush[] colors = IsMono
                ? new[] { InkBright, InkMid, InkDim, InkBright }
                : new[] { AgyBlueBrush, AgyCoralBrush, AgyEmeraldBrush, AgyGoldBrush };
            for (int row = 0; row < 4; row++)
            {
                int line = written - 3 + row;
                if (line < 0) continue;
                int seed = line * 7 + 3;
                int indent = seed % 3 == 0 ? 1 : 0;
                double width = Math.Min(1 + seed % 3.5, 3.5 - indent);
                if (row == 3 && typing) width = Math.Min(width, 1 + tick % 4 % Math.Max(1, (int)width));
                Dot(air, colors[seed % colors.Length], ox + 1.0 + indent * 0.8, 2.8 + row * 0.95, width, 0.45);
            }
            if (typing && tick % 8 < 4) Dot(air, IsMono ? InkBright : GlassLit, ox + 1.2, 6.3, 0.45, 0.45);

            int tap = tick / 2 % 2;
            Dot(air, ArmLeftUpper, 0.4, 5.0, 2.0, 0.9);
            Dot(air, ArmLeftLower, 0.4, 5.9, 0.9, typing && tap == 0 ? 1.8 : 0.9);
            Dot(air, ArmLeftLower, 1.4, 5.9, 0.9, typing && tap == 1 ? 1.8 : 0.9);
        }

        void DrawTerminal()
        {
            double tx = -4.3;
            Dot(air, IsMono ? InkMid : SteelDark, tx, 1.7, 5.2, 6.2);
            Dot(air, IsMono ? MonoScreenBrush : DarkScreen, tx + 0.45, 2.2, 4.3, 5.2);

            Dot(air, IsMono ? InkBright : AgyCoralBrush, tx + 0.75, 2.45, 0.45, 0.45);
            Dot(air, IsMono ? InkMid : AgyGoldBrush, tx + 1.4, 2.45, 0.45, 0.45);
            Dot(air, IsMono ? InkDim : AgyEmeraldBrush, tx + 2.05, 2.45, 0.45, 0.45);

            IBrush prompt = IsMono ? InkBright : AgyEmeraldBrush;
            Dot(air, prompt, tx + 0.85, 3.5, 0.4, 0.4);
            Dot(air, prompt, tx + 1.25, 3.85, 0.4, 0.4);
            Dot(air, prompt, tx + 0.85, 4.2, 0.4, 0.4);

            double cmdLen = 1.2 + (tick / 4 % 3) * 0.55;
            Dot(air, IsMono ? InkMid : ScreenGlow, tx + 1.9, 3.7, cmdLen, 0.45);
            Dot(air, IsMono ? InkDim : AgyTealBrush, tx + 0.9, 5.0, 2.5, 0.42);
            Dot(air, IsMono ? InkMid : ScreenGlow, tx + 0.9, 5.9, 2.1, 0.42);

            if (tick % 6 < 3)
                Dot(air, prompt, tx + 3.5, 5.9, 0.6, 0.6);

            Dot(gear, BodyBrushAt(2.0, 5.0), 0.6, 5.0, 1.6, 0.85);
        }

        void DrawBook()
        {
            Dot(gear, IsMono ? MonoScreenBrush : DarkScreen, 0.5, 4.3, 10.0, 3.0);
            Dot(gear, IsMono ? InkMid : AgyBlueBrush, 5.25, 4.3, 0.5, 3.0);
            IBrush pageA = IsMono ? InkBright : AgyGoldBrush;
            IBrush pageB = IsMono ? InkMid : AgyEmeraldBrush;
            Dot(gear, pageA, 1.5, 5.0, 3.0, 0.4);
            Dot(gear, pageB, 6.5, 5.0, 3.0, 0.4);
            Dot(gear, pageA, 1.5, 6.0, 3.0, 0.4);
            Dot(gear, pageB, 6.5, 6.0, 3.0, 0.4);
            if (tick % 50 < 5) Dot(gear, InkBright, 2.5 + tick % 50, 3.9, 1.0, 3.4);
        }

        void DrawMagnifier()
        {
            double shift = Math.Round(Math.Sin(tick * 0.14) * 2.8);
            double gx = 3.5 + shift, gy = -2.4;
            Shape(air, IsMono ? InkBright : Blue, gx, gy, ".###.", "#...#", "#...#", ".###.");
            Dot(air, IsMono ? InkMid : AgyBlueBrush, gx + 4, gy + 3.8, 0.9, 0.9);
            Dot(air, IsMono ? InkDim : AgyTealBrush, gx + 4.7, gy + 4.5, 0.8, 0.8);
            if (tick % 8 < 4) Dot(air, IsMono ? InkMid : EyeWhite, gx + 2, -0.9, 1.0, 1.0);
        }

        void DrawGlobe()
        {
            double gx = 8.6, gy = -1.0;
            Shape(air, IsMono ? InkBright : Blue, gx, gy, ".###.", "#...#", "#...#", ".###.");
            Dot(air, IsMono ? InkMid : AgyBlueBrush, gx + 1, gy + 1.5, 3.0, 0.45);
            double bandW = 1.2 + Math.Round(Math.Sin(tick * 0.25) * 0.9);
            Dot(air, IsMono ? InkBright : AgyGoldBrush, gx + bandW, gy + 0.5, 0.65, 3.0);
        }

        void DrawWaves()
        {
            int ring = tick / 3 % 3;
            for (int i = 0; i <= ring; i++)
            {
                double h = 3.6 - i * 0.85, top = 4.5 - h / 2;
                IBrush col = i == ring ? (IsMono ? InkBright : Blue) : (IsMono ? InkMid : AgyBlueBrush);
                Dot(air, col, -0.4 - i * 0.95, top, 0.75, h);
                Dot(air, col, 10.6 + i * 0.95, top, 0.75, h);
            }
        }

        void DrawSpeechBubbles()
        {
            int p = tick / 3 % 4;
            if (p >= 1) Dot(air, IsMono ? InkBright : EyeWhite, 10.3, 3.8, 0.9, 0.9);
            if (p >= 2) Dot(air, IsMono ? InkMid : Blue, 11.4, 2.9, 0.9, 0.9);
            if (p >= 3) Dot(air, IsMono ? InkDim : AgyVioletBrush, 12.5, 2.0, 0.9, 0.9);
        }

        void DrawTypingScene()
        {
            double ky = 6.2;
            Dot(gear, IsMono ? MonoCaseBrush : SteelDark, 1.4, ky, 8.2, 1.4);
            int activeKey = tick / 2 % 4;
            for (int i = 0; i < 4; i++)
            {
                bool pressed = i == activeKey;
                IBrush keyCol = pressed ? (IsMono ? InkBright : Blue) : (IsMono ? InkMid : Cloud);
                Dot(gear, keyCol, 2.1 + i * 1.8, ky + (pressed ? 0.45 : 0.25), 1.1, 0.55);
            }
            bool leftDown = tick % 4 < 2;
            double leftY = leftDown ? 5.3 : 4.8;
            double rightY = leftDown ? 4.8 : 5.3;
            Dot(gear, BodyBrushAt(2.0, leftY), 1.6, leftY, 0.65, 0.9);
            Dot(gear, BodyBrushAt(9.0, rightY), 8.7, rightY, 0.65, 0.9);

            Dot(air, IsMono ? MonoCaseBrush : Paper, 8.7, -0.9, 4.2, 2.0);
            for (int d = 0; d < 3; d++)
            {
                bool up = (tick / 3 + d) % 3 == 0;
                IBrush dc = d == 0 ? (IsMono ? InkBright : AgyGoldBrush) : (d == 1 ? (IsMono ? InkMid : AgyEmeraldBrush) : (IsMono ? InkBright : Blue));
                Dot(air, dc, 9.35 + d * 1.15, up ? -0.45 : -0.18, 0.62, 0.62);
            }
        }

        void DrawDelegatingDispatch()
        {
            Dot(gear, ArmLeftUpper, 1.5, 4.8, 0.5, 1.0);
            Dot(gear, ArmLeftLower, 1.1, 5.4, 0.5, 0.5);
            Dot(gear, BodyBrushAt(9.0, 4.2), 8.7, 4.2, 1.1, 0.65);

            IBrush cardFrame = IsMono ? MonoCaseBrush : Paper;
            IBrush cardSlot = IsMono ? InkMid : SteelDark;
            for (int row = 0; row < 2; row++)
            {
                double ny = row == 0 ? 0.1 : 3.4;
                Dot(air, cardSlot, 9.5, ny, 4.1, 2.6);
                Dot(air, cardFrame, 9.85, ny + 0.35, 3.4, 1.9);
                bool active = (tick / 4) % 2 == row;
                IBrush badge = row == 0 ? (IsMono ? InkBright : AgyGoldBrush) : (IsMono ? InkMid : AgyVioletBrush);
                Dot(air, badge, 10.2, ny + 0.7, 0.65, 0.65);
                Dot(air, active ? (IsMono ? InkBright : GlassLit) : (IsMono ? InkDim : CloudDim), 11.1, ny + 0.8, 1.5, 0.45);
                Dot(air, IsMono ? InkDim : AgyEmeraldBrush, 10.2, ny + 1.55, 2.1, 0.38);
            }

            double frac = (tick % 6) / 5.0;
            bool upper = (tick / 6) % 2 == 0;
            Dot(air, IsMono ? InkBright : AgyGoldBrush, 8.9 + frac * 0.8, 4.2 + (upper ? -2.6 : -0.1) * frac, 0.65, 0.65);
        }

        void DrawMultitaskingJuggle()
        {
            bool phase = tick % 6 < 3;
            double ly = phase ? 3.5 : 4.2;
            double ry = phase ? 4.2 : 3.5;
            Dot(gear, BodyBrushAt(2.0, ly), 1.0, ly, 0.55, 1.0);
            Dot(gear, BodyBrushAt(2.0, 4.4), 1.5, 4.4, 0.5, 0.6);
            Dot(gear, BodyBrushAt(9.0, ry), 9.45, ry, 0.55, 1.0);
            Dot(gear, BodyBrushAt(9.0, 4.4), 8.95, 4.4, 0.5, 0.6);

            IBrush[] orbPalette = IsMono
                ? new[] { InkBright, InkMid }
                : new[] { AgyGoldBrush, AgyEmeraldBrush, Blue, AgyVioletBrush, AgyCoralBrush, AgyBlueBrush, AgyTealBrush, EyeWhite };

            int orbCount = MascotCore.ResolveOrbCount(activeSessionCount);
            double orbSize = orbCount >= 6 ? 0.9 : 1.05;
            for (int i = 0; i < orbCount; i++)
            {
                double a = tick * 0.24 + i * (Math.PI * 2.0 / orbCount);
                double ox = 5.1 + Math.Cos(a) * 3.9;
                double oy = -0.4 + Math.Sin(a) * 1.55;
                Dot(air, orbPalette[i % orbPalette.Length], ox, oy, orbSize, orbSize);
                double pa = a - 0.36;
                Dot(air, IsMono ? InkDim : AgyOrbitDim, 5.2 + Math.Cos(pa) * 3.9, -0.32 + Math.Sin(pa) * 1.55, 0.45, 0.45);
            }
        }

        void DrawBackgroundServer()
        {
            bool beat = tick % 10 < 5;
            double rx = 9.0;
            Dot(air, IsMono ? MonoCaseBrush : Paper, rx, 0.6, 3.8, 4.6);
            Dot(air, IsMono ? InkMid : SteelDark, rx + 0.35, 1.0, 3.1, 1.5);
            Dot(air, IsMono ? InkMid : SteelDark, rx + 0.35, 3.1, 3.1, 1.5);

            IBrush led1 = beat ? (IsMono ? InkBright : AgyEmeraldBrush) : (IsMono ? InkDim : AgyTealBrush);
            IBrush led2 = !beat ? (IsMono ? InkBright : GlassLit) : (IsMono ? InkDim : AgyBlueBrush);
            Dot(air, led1, rx + 0.8, 1.45, 0.65, 0.65);
            Dot(air, led2, rx + 0.8, 3.55, 0.65, 0.65);
            Dot(air, IsMono ? InkBright : Cloud, rx + 1.9, 1.6, 1.2, 0.35);
            Dot(air, IsMono ? InkMid : Cloud, rx + 1.9, 3.7, 1.2, 0.35);
        }

        void DrawZzz()
        {
            int p = tick / 10 % 4;
            if (p >= 1) Shape(air, IsMono ? InkDim : CloudDim, 8.6, -1.1, "###", "..#", ".#.", "###");
            if (p >= 2) Shape(air, IsMono ? InkBright : Blue, 11.4, -2.5, "####", "..#.", ".#..", "####");
        }

        void DrawExclamation()
        {
            if (tick % 10 < 2) return;
            Dot(air, IsMono ? InkBright : Amber, 5.0, -2.3, 1, 2.2);
            Dot(air, IsMono ? InkBright : Amber, 5.0, 0.3, 1, 0.8);
        }

        void DrawQuestion()
        {
            if (tick % 16 < 2) return;
            Shape(air, IsMono ? InkBright : Blue, 4.0, -2.3, ".##.", "...#", "..#.");
            Dot(air, IsMono ? InkBright : Blue, 6.0, 0.5, 0.9, 0.9);
        }

        void DrawLowUsageFaceAndSweat(bool compact, bool shiftedLeft, bool drawMouth, double gx, double gy, bool closed)
        {
            double eyeShiftX = shiftedLeft ? -0.25 : 0.0;
            double eyeY = compact ? 4.15 : 3.45;
            double mouthY = compact ? 5.05 : 4.45;
            if (closed)
            {
                DrawShutEyes(3.90 + eyeShiftX, eyeY + 0.22, 6.22 + eyeShiftX, eyeY + 0.22);
            }
            else
            {
                Dot(gear, EyePrimary, 3.90 + eyeShiftX, eyeY, 0.82, 0.52);
                Dot(gear, EyePrimary, 6.22 + eyeShiftX, eyeY, 0.82, 0.52);
                DrawPupilDot(3.90 + eyeShiftX, eyeY, 0.82, 0.52, gx, gy, 0.27, 0.05, 0.04, EyePupil);
                DrawPupilDot(6.22 + eyeShiftX, eyeY, 0.82, 0.52, gx, gy, 0.27, 0.05, 0.04, EyePupil);
            }
            if (drawMouth && !compact)
                Dot(gear, EyePrimary, 5.15 + eyeShiftX, mouthY, 0.72, 0.25);

            int drop = tick % 12;
            if (drop < 9)
            {
                double dy = drop * 0.14;
                double sy = (compact ? 3.25 : 2.15) + dy;
                Dot(air, IsMono ? InkBright : GlassLit, 7.45, sy, 0.36, 0.52);
                Dot(air, IsMono ? InkMid : LightPaper, 7.45, sy - 0.16, 0.36, 0.22);
            }
        }

        void DrawLowUsageScene(bool drawFace, double gx, double gy, bool closed)
        {
            Dot(gear, ArmLeftUpper, 1.5, 5.0, 0.5, 1.0);
            Dot(gear, ArmLeftLower, 1.1, 5.6, 0.5, 0.5);
            Dot(gear, ArmRightUpper, 9.0, 5.0, 0.5, 1.0);
            Dot(gear, ArmRightLower, 9.4, 5.6, 0.5, 0.5);

            if (drawFace)
                DrawLowUsageFaceAndSweat(false, false, true, gx, gy, closed);

            double bx = 8.4, by = 0.0;
            IBrush shellCol = IsMono ? InkMid : Steel;
            IBrush bgCol = IsMono ? MonoScreenBrush : Paper;
            IBrush warnCol = IsMono ? InkBright : Amber;
            Dot(air, shellCol, bx, by, 4.0, 2.1);
            Dot(air, shellCol, bx + 4.0, by + 0.5, 0.42, 1.1);
            Dot(air, bgCol, bx + 0.36, by + 0.36, 3.28, 1.38);
            if (tick % 8 < 5)
                Dot(air, warnCol, bx + 0.58, by + 0.56, 0.84, 0.98);
            Dot(air, IsMono ? InkDim : SteelDark, bx + 1.62, by + 0.56, 0.76, 0.98);
            Dot(air, IsMono ? InkDim : SteelDark, bx + 2.58, by + 0.56, 0.76, 0.98);

            DrawQuotaScopeBadge(bx + 0.25, by - 2.05, LimitScope);
        }

        void DrawQuotaExhaustedScene(bool drawFace)
        {
            Dot(gear, ArmLeftUpper, 1.6, 5.4, 0.5, 0.9);
            Dot(gear, ArmLeftLower, 1.2, 6.0, 0.5, 0.45);
            Dot(gear, ArmRightUpper, 8.9, 5.4, 0.5, 0.9);
            Dot(gear, ArmRightLower, 9.3, 6.0, 0.5, 0.45);

            if (drawFace)
            {
                if (tick % 14 < 12)
                {
                    Dot(gear, EyePrimary, 3.90, 3.72, 0.82, 0.28);
                    Dot(gear, EyePrimary, 6.22, 3.72, 0.82, 0.28);
                }
                Dot(gear, EyePrimary, 5.2, 4.55, 0.62, 0.24);
            }

            Dot(air, IsLight ? LightShadowBrush : AgyShadowBrush, 2.4, 8.75, 6.2, 0.4);

            double bx = 8.2, by = 0.0;
            bool pulseOn = tick % 8 < 5;
            IBrush rimCol = pulseOn ? (IsMono ? InkBright : ErrorRedBrush) : (IsMono ? InkDim : SteelDark);
            IBrush bgCol = IsMono ? MonoScreenBrush : Paper;
            Dot(air, rimCol, bx, by, 4.0, 2.1);
            Dot(air, rimCol, bx + 4.0, by + 0.5, 0.42, 1.1);
            Dot(air, bgCol, bx + 0.36, by + 0.36, 3.28, 1.38);
            if (pulseOn)
            {
                Dot(air, rimCol, bx + 1.50, by + 0.66, 0.36, 0.36);
                Dot(air, rimCol, bx + 2.10, by + 0.66, 0.36, 0.36);
                Dot(air, rimCol, bx + 1.80, by + 0.92, 0.36, 0.36);
                Dot(air, rimCol, bx + 1.50, by + 1.16, 0.36, 0.36);
                Dot(air, rimCol, bx + 2.10, by + 1.16, 0.36, 0.36);
            }
            DrawQuotaScopeBadge(bx + 0.2, by - 2.05, LimitScope);

            double hx = -1.5, hy = 0.4;
            IBrush hCol = IsMono ? InkMid : Steel;
            IBrush sandCol = IsMono ? InkBright : AgyGoldBrush;
            Dot(air, hCol, hx, hy, 2.0, 0.34);
            Dot(air, hCol, hx + 0.32, hy + 0.34, 1.36, 0.55);
            Dot(air, hCol, hx + 0.68, hy + 0.89, 0.64, 0.38);
            Dot(air, hCol, hx + 0.32, hy + 1.27, 1.36, 0.55);
            Dot(air, hCol, hx, hy + 1.82, 2.0, 0.34);
            if (tick % 6 < 3) Dot(air, sandCol, hx + 0.65, hy + 0.42, 0.7, 0.38);
            else Dot(air, sandCol, hx + 0.65, hy + 1.40, 0.7, 0.38);
        }

        void DrawQuotaScopeBadge(double ox, double oy, QuotaLimitScope scope)
        {
            QuotaLimitScope eff = scope == QuotaLimitScope.None ? ((tick / 16) % 2 == 0 ? QuotaLimitScope.FiveHour : QuotaLimitScope.Weekly) : scope;
            IBrush col;
            string[] glyphs;
            if (eff == QuotaLimitScope.Weekly)
            {
                col = IsMono ? InkBright : AgyGoldBrush;
                glyphs = new[] { "W", "K" };
            }
            else if (eff == QuotaLimitScope.Both)
            {
                col = IsMono ? InkBright : AgyCoralBrush;
                glyphs = new[] { "5", "+", "W" };
            }
            else
            {
                col = IsMono ? InkBright : GlassLit;
                glyphs = new[] { "5", "H" };
            }

            const double s = 0.32;
            double x = ox;
            for (int g = 0; g < glyphs.Length; g++)
            {
                string[] rows = MiniGlyphRows(glyphs[g]);
                for (int r = 0; r < rows.Length; r++)
                    for (int c = 0; c < rows[r].Length; c++)
                        if (rows[r][c] == '#')
                            Dot(air, col, x + c * s, oy + r * s, s, s);
                x += (rows[0].Length + 1) * s;
            }
        }

        static string[] MiniGlyphRows(string ch)
        {
            switch (ch)
            {
                case "5": return new[] { "###", "#..", "###", "..#", "###" };
                case "H": return new[] { "#.#", "#.#", "###", "#.#", "#.#" };
                case "W": return new[] { "#...#", "#...#", "#.#.#", "##.##", "#...#" };
                case "K": return new[] { "#.#", "#.#", "##.", "#.#", "#.#" };
                case "+": return new[] { "...", ".#.", "###", ".#.", "..." };
                default: return new[] { "###" };
            }
        }

        void DrawErrorLightning()
        {
            if (tick % 8 < 2) return;
            IBrush mark = IsMono ? InkBright : ErrorRedBrush;
            Dot(air, mark, 5.0, -3.4, 1.0, 2.2);
            Dot(air, mark, 5.0, -0.8, 1.0, 0.85);
        }

        void DrawPressSparkle()
        {
            double dy = (6 - Math.Min(6, pressTicks)) * 0.16;
            IBrush leftStar = IsMono ? InkBright : Spark;
            IBrush rightStar = IsMono ? InkMid : GlassLit;
            Dot(air, leftStar, 0.75, -1.55 - dy, 0.38, 1.08);
            Dot(air, leftStar, 0.40, -1.20 - dy, 1.08, 0.38);
            Dot(air, rightStar, 9.75, -1.65 - dy, 0.38, 1.08);
            Dot(air, rightStar, 9.40, -1.30 - dy, 1.08, 0.38);
            if (pressTicks >= 4)
            {
                Dot(air, IsMono ? InkMid : AgyGoldBrush, 1.65, -0.45 - dy * 0.5, 0.35, 0.35);
                Dot(air, IsMono ? InkBright : SparkHot, 8.85, -0.55 - dy * 0.5, 0.35, 0.35);
            }
        }

        void DrawEighthNote(Canvas layer, IBrush fill, double x, double y)
        {
            Dot(layer, fill, x, y, 0.38, 1.25);
            Dot(layer, fill, x + 0.38, y, 0.55, 0.4);
            Dot(layer, fill, x - 0.32, y + 1.0, 0.72, 0.46);
        }

        void DrawDanceNotes()
        {
            int n = tick / 3 % 4;
            IBrush leftCol = IsMono ? InkBright : AgyGoldBrush;
            IBrush rightCol = IsMono ? InkMid : GlassLit;
            DrawEighthNote(air, leftCol, -0.2, 0.6 - n * 0.3);
            DrawEighthNote(air, rightCol, 10.1, 0.2 - (n + 2) % 4 * 0.3);
        }

        void DrawHeadphones(bool compact)
        {
            double yBase = compact ? 1.4 : -0.45;
            IBrush frameCol = IsMono ? InkMid : Steel;
            IBrush cushionCol = IsMono ? MonoScreenBrush : Paper;
            IBrush accentCol = IsMono ? InkBright : GlassLit;

            var mask = MascotCore.HeadphonesMask;
            for (int r = 0; r < mask.Length; r++)
            {
                string row = mask[r];
                for (int c = 0; c < row.Length; c++)
                {
                    char ch = row[c];
                    if (ch == '.') continue;
                    IBrush fill = ch == 'A' ? accentCol : (ch == 'C' ? cushionCol : frameCol);
                    bool hasRight = c + 1 < row.Length && row[c + 1] == ch;
                    bool hasBottom = r + 1 < mask.Length && mask[r + 1][c] == ch;
                    Dot(gear, fill, c * 0.5, yBase + r * 0.5, 0.5 + (hasRight ? 0.03 : 0.0), 0.5 + (hasBottom ? 0.03 : 0.0));
                }
            }
        }

        void DrawMusicNotes(bool compact)
        {
            int t1 = tick / 3 % 6;
            int t2 = (tick / 3 + 3) % 6;
            double lift1 = (t1 <= 3 ? t1 : 6 - t1) * 0.28;
            double lift2 = (t2 <= 3 ? t2 : 6 - t2) * 0.28;

            IBrush c1 = IsMono ? InkBright : GlassLit;
            IBrush c2 = IsMono ? InkMid : AgyGoldBrush;

            double lx = compact ? -0.95 : -0.45;
            double ly = (compact ? 0.70 : -0.50) - lift1;
            Dot(air, c1, lx, ly, 1.75, 0.38);
            Dot(air, c1, lx, ly + 0.38, 0.38, 0.95);
            Dot(air, c1, lx + 1.37, ly + 0.38, 0.38, 0.95);
            Dot(air, c1, lx - 0.32, ly + 1.1, 0.72, 0.46);
            Dot(air, c1, lx + 1.05, ly + 1.1, 0.72, 0.46);

            if (!compact)
                DrawEighthNote(air, c2, 9.9, -0.70 - lift2);
        }
    }
}
