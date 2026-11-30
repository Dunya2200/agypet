using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace AgyPet
{
    // Pixel-art Antigravity companion supporting two official skins:
    //  1) "classic" — refined CLI pixel-art arch in official Antigravity logo colors
    //                 (yellow-green upper-left, fiery orange-red upper-right, vivid blue core & legs, violet right shoulder)
    //  2) "dark"    — sleek new monochrome obsidian/graphite Antigravity remake with luminous white eyes
    public class Mascot : Canvas
    {
        public const string ClassicSkin = MascotCore.ClassicSkin;
        public const string DarkSkin = MascotCore.DarkSkin;
        public const string LightSkin = MascotCore.LightSkin;

        // Shared neutral & eye brushes
        static readonly Brush EyeDark = Frozen(Color.FromRgb(0x0B, 0x12, 0x20));
        static readonly Brush EyeCharcoal = Frozen(Color.FromRgb(0x20, 0x21, 0x24));
        static readonly Brush EyeWhite = Frozen(Color.FromRgb(0xF8, 0xFA, 0xFC));
        static readonly Brush EyeSoftSilver = Frozen(Color.FromRgb(0xCB, 0xD5, 0xE1));
        static readonly Brush SlateLight = Frozen(Color.FromRgb(0x64, 0x74, 0x8B));
        static readonly Brush LightPaper = Frozen(Color.FromRgb(0xE2, 0xE8, 0xF0));
        static readonly Brush Cloud = Frozen(Color.FromRgb(0xE2, 0xE8, 0xF0));
        static readonly Brush CloudDim = Frozen(Color.FromRgb(0x64, 0x74, 0x8B));
        static readonly Brush Steel = Frozen(Color.FromRgb(0x94, 0xA3, 0xB8));
        static readonly Brush SteelDark = Frozen(Color.FromRgb(0x3F, 0x4A, 0x5C));
        static readonly Brush DarkCase = Frozen(Color.FromRgb(0x27, 0x27, 0x2A));
        static readonly Brush DarkScreen = Frozen(Color.FromRgb(0x18, 0x18, 0x1B));
        static readonly Brush ScreenGlow = Frozen(Color.FromRgb(0xE2, 0xE8, 0xF0));
        static readonly Brush GlassLit = Frozen(Color.FromRgb(0x38, 0xBD, 0xF8));
        static readonly Brush Spark = Frozen(Color.FromRgb(0xFF, 0xD2, 0x4A));
        static readonly Brush SparkHot = Frozen(Color.FromRgb(0xFF, 0xF6, 0xD6));
        static readonly Brush Amber = Frozen(Color.FromRgb(0xF5, 0x9E, 0x0B));
        static readonly Brush Blue = Frozen(Color.FromRgb(0x38, 0xBD, 0xF8));
        static readonly Brush Paper = Frozen(Color.FromRgb(0x0F, 0x17, 0x2A));
        static readonly Brush MonoPaper = Frozen(Color.FromRgb(0x18, 0x18, 0x1B));

        // Official Antigravity Logo colors (sampled directly from the main Antigravity logo)
        static readonly Color AgyBlueCore = Color.FromRgb(0x1E, 0x78, 0xFF);
        static readonly Color AgyBlueLeg = Color.FromRgb(0x2C, 0x86, 0xFF);
        static readonly Color AgyGold = Color.FromRgb(0xF8, 0xC6, 0x18);
        static readonly Color AgyLime = Color.FromRgb(0x4E, 0xC4, 0x46);
        static readonly Color AgyTeal = Color.FromRgb(0x1F, 0xA8, 0xD8);
        static readonly Color AgyOrange = Color.FromRgb(0xFA, 0x74, 0x20);
        static readonly Color AgyCoral = Color.FromRgb(0xEF, 0x44, 0x3A);
        static readonly Color AgyViolet = Color.FromRgb(0x7B, 0x61, 0xEC);

        static readonly Brush AgyBlueBrush = Frozen(AgyBlueCore);
        static readonly Brush AgySkyBrush = Frozen(AgyBlueLeg);
        static readonly Brush AgyTealBrush = Frozen(AgyTeal);
        static readonly Brush AgyGoldBrush = Frozen(AgyGold);
        static readonly Brush AgyCoralBrush = Frozen(AgyCoral);
        static readonly Brush AgyEmeraldBrush = Frozen(AgyLime);
        static readonly Brush AgyVioletBrush = Frozen(AgyViolet);
        static readonly Brush AgyOrbitDim = Frozen(Color.FromRgb(0x94, 0xA3, 0xB8));
        static readonly Brush AgyShadowBrush = Frozen(Color.FromArgb(0x88, 0x07, 0x07, 0x09));
        static readonly Brush LightShadowBrush = Frozen(Color.FromArgb(0x66, 0xF4, 0xF4, 0xF5));
        static readonly Brush ErrorRedBrush = Frozen(Color.FromRgb(0xEF, 0x44, 0x44));

        // Dark Monochrome Remake palette + exact luminance-inverted Light Remake palette
        static readonly Brush MonoBright = Frozen(Color.FromRgb(0xF4, 0xF4, 0xF5));
        static readonly Brush MonoMid = Frozen(Color.FromRgb(0xA1, 0xA1, 0xAA));
        static readonly Brush MonoDim = Frozen(Color.FromRgb(0x52, 0x52, 0x5B));
        static readonly Brush LightMonoBright = Frozen(Color.FromRgb(0x0B, 0x0B, 0x0A));
        static readonly Brush LightMonoMid = Frozen(Color.FromRgb(0x5E, 0x5E, 0x55));
        static readonly Brush LightMonoDim = Frozen(Color.FromRgb(0xAD, 0xAD, 0xA4));
        static readonly Brush LightCase = Frozen(Color.FromRgb(0xD8, 0xD8, 0xD5));
        static readonly Brush LightScreen = Frozen(Color.FromRgb(0xE7, 0xE7, 0xE4));

        Brush Pick(Brush classic, Brush dark, Brush light) { return IsDark ? dark : (IsLight ? light : classic); }
        Brush InkBright { get { return IsLight ? LightMonoBright : MonoBright; } }
        Brush InkMid { get { return IsLight ? LightMonoMid : MonoMid; } }
        Brush InkDim { get { return IsLight ? LightMonoDim : MonoDim; } }
        Brush MonoCaseBrush { get { return IsLight ? LightCase : DarkCase; } }
        Brush MonoScreenBrush { get { return IsLight ? LightScreen : DarkScreen; } }
        bool IsMono { get { return IsDark || IsLight; } }

        // 20 x 18 Antigravity Arch silhouette (refined from CLI pixel logo + official arch curvature)
        static readonly string[] AgyArchMask =
        {
            "........####........",
            ".......######.......",
            "......########......",
            "......########......",
            ".....##########.....",
            ".....##########.....",
            ".....##########.....",
            "....############....",
            "....############....",
            "....############....",
            "....####....####....",
            "...####......####...",
            "...###........###...",
            "...###........###...",
            "..###..........###..",
            ".###............###.",
            ".##..............##.",
            "##................##",
        };

        // Alternating one-leg hop masks preserving 100% exact Idle body colors per pixel
        static readonly string[] AgyDanceLeftMask =
        {
            "........####........",
            ".......######.......",
            "......########......",
            "......########......",
            ".....##########.....",
            ".....##########.....",
            ".....##########.....",
            "....############....",
            "....############....",
            "....############....",
            "....####....####....",
            "...####......####...",
            "...###........###...",
            "...###........###...",
            "..###..........####.",
            ".###...........###..",
            ".##.................",
            "##..................",
        };

        static readonly string[] AgyDanceRightMask =
        {
            "........####........",
            ".......######.......",
            "......########......",
            "......########......",
            ".....##########.....",
            ".....##########.....",
            ".....##########.....",
            "....############....",
            "....############....",
            "....############....",
            "....####....####....",
            "...####......####...",
            "...###........###...",
            "...###........###...",
            ".####..........###..",
            "..###...........###.",
            ".................##.",
            "..................##",
        };

        // Compact rounded capsule for Sleeping
        static readonly string[] AgyCompactMask =
        {
            "....................",
            "....................",
            "....................",
            "....................",
            "......########......",
            ".....##########.....",
            "....############....",
            "....############....",
            "....############....",
            "....############....",
            "....############....",
            "....############....",
            ".....##########.....",
            "......########......",
            "....................",
            "....................",
            "....................",
            "....................",
        };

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

        readonly ScaleTransform recoilTransform = new ScaleTransform(1.0, 1.0);
        int tick, blinkAt, blinkLeft, glanceAt, glance;
        int hurtTicks;
        int pressTicks;
        int danceTicks;
        int clickStreak;
        DateTime lastClickUtc = DateTime.MinValue;
        MascotMood lastClickMood = MascotMood.Idle;
        double lookX, lookY, lookTargetX, lookTargetY;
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

        public Mascot(double pixelSize, string skin = ClassicSkin)
        {
            px = pixelSize;
            SkinName = NormalizeSkin(skin);
            ClipToBounds = false;
            sprite.RenderTransformOrigin = new Point(0.0, 0.0);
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
            Loaded += (s, e) => { Step(); timer.Start(); };
            Unloaded += (s, e) => timer.Stop();
            Step();
        }

        public static string NormalizeSkin(string skin)
        {
            return MascotCore.NormalizeSkin(skin);
        }

        public void SetSkin(string skin)
        {
            string next = NormalizeSkin(skin);
            if (next == SkinName) return;
            SkinName = next;
            BuildSprite();
            Step();
        }

        public void Snap(int atTick)
        {
            tick = atTick;
            blinkLeft = 0;
            glance = 0;
            Step();
        }

        // Subtle tactile press wince (waking from sleep or rapid continuous multi-press while working): "> <" eyes + damped recoil.
        public void Poke()
        {
            if (Mood == MascotMood.Sleeping) return;
            pressTicks = 0;
            danceTicks = 0;
            hurtTicks = 8;
            Step(false);
        }

        // Crisp normal single-press elastic squish without hearts or sudden snaps.
        public void Press()
        {
            if (Mood == MascotMood.Sleeping) return;
            hurtTicks = 0;
            pressTicks = 6;
            Step(false);
        }

        public void CancelHurt()
        {
            hurtTicks = 0;
            pressTicks = 0;
            recoilTransform.ScaleX = 1.0;
            recoilTransform.ScaleY = 1.0;
        }

        // Single press -> crisp tactile Press() squish;
        // Continuous rapid multi-press (3+ within ~1.1s per gap) -> Dance in Idle, Annoyed Poke() while working,
        // and resets streak immediately so the next single click afterward performs a normal Press().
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

        // Playful alternating leg-hop dance on click (Idle only)
        public void Dance()
        {
            if (Mood != MascotMood.Idle || hurtTicks > 0) return;
            pressTicks = 0;
            danceTicks = 24;
            Step(false);
        }

        public static void NormalizeLookOffset(double dx, double dy, out double nx, out double ny)
        {
            nx = Math.Max(-1.0, Math.Min(1.0, Math.Tanh(dx / 220.0)));
            ny = Math.Max(-1.0, Math.Min(1.0, Math.Tanh(dy / 160.0)));
        }

        public void SetLookOffset(double nx, double ny)
        {
            lookTargetX = Math.Max(-1.0, Math.Min(1.0, nx));
            lookTargetY = Math.Max(-1.0, Math.Min(1.0, ny));
        }

        internal void StepFrame()
        {
            Step();
        }

        public void RefreshVisuals()
        {
            Step(false);
        }

        bool IsDark { get { return SkinName == DarkSkin; } }
        bool IsLight { get { return SkinName == LightSkin; } }

        void BuildSprite()
        {
            Width = 11.0 * px;
            Height = 9.0 * px;
            sprite.Width = Width;
            sprite.Height = Height;
            recoilTransform.CenterX = 5.5 * px;
            recoilTransform.CenterY = 9.0 * px;

            sprite.Children.Clear();
            archNormalLayer.Children.Clear();
            archDanceLeftLayer.Children.Clear();
            archDanceRightLayer.Children.Clear();
            archCompactLayer.Children.Clear();
            gear.Children.Clear();
            air.Children.Clear();

            RenderPixelMask(archNormalLayer, AgyArchMask, false);
            RenderPixelMask(archDanceLeftLayer, AgyDanceLeftMask, false);
            RenderPixelMask(archDanceRightLayer, AgyDanceRightMask, false);
            RenderPixelMask(archCompactLayer, AgyCompactMask, true);
            archDanceLeftLayer.Visibility = Visibility.Collapsed;
            archDanceRightLayer.Visibility = Visibility.Collapsed;
            archCompactLayer.Visibility = Visibility.Collapsed;
            sprite.Children.Add(archNormalLayer);
            sprite.Children.Add(archDanceLeftLayer);
            sprite.Children.Add(archDanceRightLayer);
            sprite.Children.Add(archCompactLayer);
            sprite.Children.Add(gear);
        }

        void RenderPixelMask(Canvas layer, string[] mask, bool compact)
        {
            for (int r = 0; r < mask.Length; r++)
            {
                string row = mask[r];
                for (int c = 0; c < row.Length; c++)
                {
                    if (row[c] != '#') continue;
                    double x = 0.5 + c * 0.5;
                    double y = r * 0.5;
                    bool hasLeft = c > 0 && row[c - 1] == '#';
                    bool hasRight = c + 1 < row.Length && row[c + 1] == '#';
                    bool hasTop = r > 0 && mask[r - 1][c] == '#';
                    bool hasBottom = r + 1 < mask.Length && mask[r + 1][c] == '#';

                    double u = c / 19.0;
                    double v = r / 17.0;
                    Color col = IsDark
                        ? DarkArchPixelColor(u, v, compact, !hasTop, !hasLeft || !hasRight, !hasBottom)
                        : IsLight
                            ? LightArchPixelColor(u, v, compact, !hasTop, !hasLeft || !hasRight, !hasBottom)
                            : OfficialArchPixelColor(u, v, compact, !hasTop, !hasBottom && r >= 8 && r <= 12 && c >= 6 && c <= 13);

                    double bleedX = hasRight ? 0.03 : 0.0;
                    double bleedY = hasBottom ? 0.03 : 0.0;
                    Dot(layer, Frozen(col), x, y, 0.5 + bleedX, 0.5 + bleedY);
                }
            }
        }

        public static Color OfficialArchPixelColor(double u, double v, bool compact, bool topEdge, bool innerArch)
        {
            var r = MascotCore.OfficialArchPixel(u, v, compact, topEdge, innerArch);
            return Color.FromRgb(r.R, r.G, r.B);
        }

        public static Color DarkArchPixelColor(double u, double v, bool compact, bool topEdge, bool sideEdge, bool bottomEdge)
        {
            var r = MascotCore.DarkArchPixel(u, v, compact, topEdge, sideEdge, bottomEdge);
            return Color.FromRgb(r.R, r.G, r.B);
        }

        public static Color LightArchPixelColor(double u, double v, bool compact, bool topEdge, bool sideEdge, bool bottomEdge)
        {
            var r = MascotCore.LightArchPixel(u, v, compact, topEdge, sideEdge, bottomEdge);
            return Color.FromRgb(r.R, r.G, r.B);
        }

        void Dot(Canvas layer, Brush fill, double x, double y, double w = 1, double h = 1)
        {
            var r = new Rectangle { Fill = fill, Width = w * px, Height = h * px };
            SetLeft(r, x * px);
            SetTop(r, y * px);
            layer.Children.Add(r);
        }

        void Shape(Canvas layer, Brush fill, double x, double y, params string[] rows)
        {
            for (int row = 0; row < rows.Length; row++)
                for (int col = 0; col < rows[row].Length; col++)
                    if (rows[row][col] == '#') Dot(layer, fill, x + col, y + row);
        }

        void Step(bool advanceTick = true)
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

            int hopStep = (tick / 3) % 4; // 0: left foot planted, 1: hop peak, 2: right foot planted, 3: hop peak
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

            // Smooth multi-frame elastic squish & rebound on tap/poke, plus calm grounded slump on QuotaExhausted
            if (hurt)
            {
                if (hurtTicks >= 6) { recoilTransform.ScaleX = 1.07; recoilTransform.ScaleY = 0.90; }
                else if (hurtTicks >= 4) { recoilTransform.ScaleX = 0.98; recoilTransform.ScaleY = 1.03; }
                else if (hurtTicks >= 2) { recoilTransform.ScaleX = 1.02; recoilTransform.ScaleY = 0.98; }
                else { recoilTransform.ScaleX = 1.0; recoilTransform.ScaleY = 1.0; }
            }
            else if (pressed)
            {
                if (pressTicks >= 5) { recoilTransform.ScaleX = 1.07; recoilTransform.ScaleY = 0.89; }
                else if (pressTicks == 4) { recoilTransform.ScaleX = 0.97; recoilTransform.ScaleY = 1.05; }
                else if (pressTicks >= 2) { recoilTransform.ScaleX = 1.02; recoilTransform.ScaleY = 0.98; }
                else { recoilTransform.ScaleX = 1.0; recoilTransform.ScaleY = 1.0; }
            }
            else if (mood == MascotMood.QuotaExhausted)
            {
                recoilTransform.ScaleX = 1.04;
                recoilTransform.ScaleY = 0.90;
            }
            else if (recoilTransform.ScaleX != 1.0 || recoilTransform.ScaleY != 1.0)
            {
                recoilTransform.ScaleX = 1.0;
                recoilTransform.ScaleY = 1.0;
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
            archCompactLayer.Visibility = compact ? Visibility.Visible : Visibility.Collapsed;
            archDanceLeftLayer.Visibility = leftHop ? Visibility.Visible : Visibility.Collapsed;
            archDanceRightLayer.Visibility = rightHop ? Visibility.Visible : Visibility.Collapsed;
            archNormalLayer.Visibility = (!compact && !leftHop && !rightHop) ? Visibility.Visible : Visibility.Collapsed;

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

            // 1. Always render the active status's props & arms so the current status stays calm and intact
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
                    if (face) { DrawEyes(3.9, 3.1, 6.3, 3.1, closed, Math.Sin(tick * 0.14) * 0.5, -0.18 * Math.Abs(Math.Sin(tick * 0.09))); DrawMouth(); }
                    else if (lowUsageFace) { DrawMouth(); }
                    else DrawSpeechDotsOnly();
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
                    if (face) DrawWorkingFace(-0.72 + Math.Sin(tick * 0.22) * 0.28, Math.Sin(tick * 0.11) * 0.45);
                    DrawLaptop(typing);
                    break;
                case MascotMood.Terminal:
                    if (face) DrawWorkingFace(-0.72 + Math.Sin(tick * 0.22) * 0.28, Math.Sin(tick * 0.11) * 0.45);
                    DrawTerminal();
                    break;
                case MascotMood.Browsing:
                    if (face) DrawEyes(3.9, 3.1, 6.3, 3.1, false, 0.25 + Math.Sin(tick * 0.16) * 0.65, -0.3 + Math.Cos(tick * 0.22) * 0.3);
                    DrawBrowserGlobe();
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
                    DrawBang();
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

            // Headphones overlay ALWAYS renders when playing music; floating notes ONLY in Idle (not dancing) or Sleeping
            if (showHeadphones && isPlayingMusic)
            {
                DrawHeadphones(compact);
                if (MascotCore.ShouldShowMusicNotes(mood, dancing))
                    DrawMusicNotes(compact);
            }

            // Subtle "> <" wince eyes on rapid clicks; joyful mini heart & sparkle when gently petted
            if (hurt)
                DrawHurtOverlay(compact);
            else if (pressed)
                DrawPressSparkle();
        }

        // Samples the exact pixel color of the Idle arch body at (x, y) so arms and moving limbs match seamlessly.
        public Color BodyColorAt(double x, double y)
        {
            var r = MascotCore.BodyRgbAt(SkinName, x, y);
            return Color.FromRgb(r.R, r.G, r.B);
        }

        Brush BodyBrushAt(double x, double y)
        {
            return Frozen(BodyColorAt(x, y));
        }

        Brush EyePrimary { get { return IsDark ? EyeWhite : EyeDark; } }
        Brush EyeGlint { get { return IsDark ? EyeSoftSilver : EyeWhite; } }
        Brush ArmLeftUpper { get { return BodyBrushAt(2.0, 4.8); } }
        Brush ArmLeftLower { get { return BodyBrushAt(2.0, 5.4); } }
        Brush ArmRightUpper { get { return BodyBrushAt(9.0, 4.8); } }
        Brush ArmRightLower { get { return BodyBrushAt(9.0, 5.4); } }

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

        void DrawPupilDot(double ex, double ey, double ew, double eh, double gx, double gy, double pSize, double padX, double padY, Brush pupilBrush)
        {
            double tx = Math.Max(0.0, (ew - pSize) * 0.5 - padX);
            double ty = Math.Max(0.0, (eh - pSize) * 0.5 - padY);
            double pxOff = (ew - pSize) * 0.5 + ClampUnit(gx) * tx;
            double pyOff = (eh - pSize) * 0.5 + ClampUnit(gy) * ty;
            Dot(gear, pupilBrush, ex + pxOff, ey + pyOff, pSize, pSize);
        }

        void DrawEyes(double lx, double ly, double rx, double ry, bool closed, double gx = 0, double gy = 0, bool shortEyes = false)
        {
            if (closed) { DrawShutEyes(lx, ly + 0.4, rx, ry + 0.4); return; }
            const double ew = 0.90;
            double eh = shortEyes ? 0.55 : 0.92;
            double pSize = shortEyes ? 0.28 : 0.36;
            double padY = shortEyes ? 0.05 : 0.06;
            Brush pupilBrush = IsDark ? EyeDark : EyeGlint;

            Dot(gear, EyePrimary, lx, ly, ew, eh);
            Dot(gear, EyePrimary, rx, ry, ew, eh);
            DrawPupilDot(lx, ly, ew, eh, gx, gy, pSize, 0.06, padY, pupilBrush);
            DrawPupilDot(rx, ry, ew, eh, gx, gy, pSize, 0.06, padY, pupilBrush);
        }

        void DrawShutEyes(double lx, double ly, double rx, double ry)
        {
            Dot(gear, EyePrimary, lx, ly, 0.9, 0.35);
            Dot(gear, EyePrimary, rx, ry, 0.9, 0.35);
        }

        void DrawHappyEyes()
        {
            Dot(gear, EyePrimary, 3.7, 3.4, 0.4, 0.4); Dot(gear, EyePrimary, 4.1, 3.0, 0.5, 0.4); Dot(gear, EyePrimary, 4.6, 3.4, 0.4, 0.4);
            Dot(gear, EyePrimary, 6.0, 3.4, 0.4, 0.4); Dot(gear, EyePrimary, 6.4, 3.0, 0.5, 0.4); Dot(gear, EyePrimary, 6.9, 3.4, 0.4, 0.4);
        }

        void DrawWorkingFace(double gx, double gy)
        {
            DrawEyes(3.6, 3.4, 6.0, 3.4, false, gx, gy, shortEyes: true);
        }

        void DrawThinkingEyes(double gx, double gy)
        {
            // Pondering upward gaze with slightly raised brow and drifting pupils inside fixed sockets
            Dot(gear, EyePrimary, 3.9, 2.75, 0.88, 0.60);
            Dot(gear, EyePrimary, 6.3, 2.75, 0.88, 0.84);
            Brush pupilBrush = IsDark ? EyeDark : EyeWhite;
            DrawPupilDot(3.9, 2.75, 0.88, 0.60, gx, gy, 0.30, 0.06, 0.05, pupilBrush);
            DrawPupilDot(6.3, 2.75, 0.88, 0.84, gx, gy, 0.34, 0.06, 0.06, pupilBrush);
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
            Brush sclera = IsLight ? EyeDark : EyeWhite;
            Brush pupil = IsLight ? EyeWhite : EyeDark;
            Dot(gear, sclera, 3.6, 2.9, 1.25, 1.25);
            Dot(gear, sclera, 6.1, 2.9, 1.25, 1.25);
            DrawPupilDot(3.6, 2.9, 1.25, 1.25, gx, gy, 0.55, 0.08, 0.08, pupil);
            DrawPupilDot(6.1, 2.9, 1.25, 1.25, gx, gy, 0.55, 0.08, 0.08, pupil);
        }

        void DrawConfusedEyes(double gx, double gy)
        {
            Dot(gear, EyePrimary, 3.7, 3.2, 0.88, 0.88);
            DrawPupilDot(3.7, 3.2, 0.88, 0.88, gx, gy, 0.34, 0.06, 0.06, IsDark ? EyeDark : EyeWhite);
            Dot(gear, IsLight ? EyeDark : EyeWhite, 6.0, 2.8, 1.4, 1.4);
            DrawPupilDot(6.0, 2.8, 1.4, 1.4, gx, gy, 0.55, 0.10, 0.10, IsLight ? EyeWhite : EyeDark);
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

        // ---- Scenes & Props ------------------------------------------------

        void DrawIdleSparkle()
        {
            int phase = tick % 24;
            if (phase >= 18) return;
            double sx = 8.9, sy = 1.3;
            Brush core = IsMono ? InkBright : (phase < 8 ? SparkHot : EyeWhite);
            Brush rays = IsMono ? InkMid : Cloud;
            Dot(air, core, sx, sy, 0.5, 0.5);
            if (phase < 12)
            {
                Dot(air, rays, sx - 0.5, sy, 0.5, 0.5);
                Dot(air, rays, sx + 0.5, sy, 0.5, 0.5);
                Dot(air, rays, sx, sy - 0.5, 0.5, 0.5);
                Dot(air, rays, sx, sy + 0.5, 0.5, 0.5);
            }
        }

        // Thinking: trailing neural bubbles + glowing Antigravity thought cloud (zero orbital rings)
        void DrawThoughtCloud()
        {
            int pulse = tick / 3 % 3;
            Brush cloudBg = IsMono ? MonoCaseBrush : Paper;
            Brush cloudRim = IsMono ? InkMid : AgyBlueBrush;
            Dot(air, cloudRim, 8.4, 0.6, 0.5, 0.5);
            Dot(air, cloudRim, 9.1, -0.2, 0.75, 0.75);
            Dot(air, cloudRim, 8.7, -2.6, 4.8, 2.2);
            Dot(air, cloudBg, 9.1, -2.25, 4.0, 1.5);

            Brush[] sparks = IsMono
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
            Brush c1 = IsMono ? InkBright : AgyCoralBrush;
            Brush c2 = IsMono ? InkMid : AgyEmeraldBrush;
            Brush c3 = IsMono ? InkBright : AgyGoldBrush;
            Brush c4 = IsMono ? InkMid : GlassLit;
            Brush c5 = IsMono ? InkDim : AgyBlueBrush;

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
            Brush[] colors = IsMono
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

        void DrawMagnifier()
        {
            double gx = 3.5 + Math.Round(Math.Sin(tick * 0.14) * 2.8);
            Brush rim = IsMono ? InkBright : GlassLit;
            Brush handle = IsMono ? InkMid : AgyBlueBrush;
            Brush glint = IsMono ? InkMid : EyeWhite;
            Shape(air, rim, gx, -2.4,
                ".###.",
                "#...#",
                "#...#",
                ".###.");
            Dot(air, handle, gx + 4, 1.4);
            Dot(air, handle, gx + 5, 2.3);
            if (tick % 8 < 4) Dot(air, glint, gx + 2, -0.9, 1, 1);
        }

        void DrawBook()
        {
            double bx = 0.5;
            Dot(gear, IsMono ? MonoScreenBrush : Paper, bx, 4.3, 5, 3);
            Dot(gear, IsMono ? MonoScreenBrush : Paper, bx + 5, 4.3, 5, 3);
            Dot(gear, IsMono ? InkMid : AgyBlueBrush, bx + 4.75, 4.3, 0.5, 3);
            Brush line1 = IsMono ? InkBright : AgyGoldBrush;
            Brush line2 = IsMono ? InkMid : AgyEmeraldBrush;
            for (int line = 0; line < 2; line++)
            {
                Dot(gear, line1, bx + 1, 5.0 + line, 3, 0.4);
                Dot(gear, line2, bx + 6, 5.0 + line, 3, 0.4);
            }
            if (tick % 50 < 5) Dot(gear, InkBright, bx + 2 + tick % 50, 3.9, 1, 3.4);
        }

        void DrawWaves()
        {
            int t = tick / 3 % 3;
            Brush hot = IsMono ? InkBright : GlassLit;
            Brush cool = IsMono ? InkMid : AgyBlueBrush;
            for (int i = 0; i <= t; i++)
            {
                double h = 3.6 - i * 0.85;
                double top = 4.5 - h / 2;
                Dot(air, i == t ? hot : cool, -0.4 - i * 0.95, top, 0.75, h);
                Dot(air, i == t ? hot : cool, 10.6 + i * 0.95, top, 0.75, h);
            }
        }

        void DrawMouth()
        {
            bool wide = tick % 4 < 2;
            Dot(gear, EyePrimary, wide ? 5.12 : 5.19, wide ? 4.24 : 4.34, wide ? 0.86 : 0.72, wide ? 0.42 : 0.24);
            DrawSpeechDotsOnly();
        }

        void DrawSpeechDotsOnly()
        {
            int t = tick / 3 % 4;
            if (t >= 1) Dot(air, IsMono ? InkBright : EyeWhite, 10.3, 3.8);
            if (t >= 2) Dot(air, IsMono ? InkMid : GlassLit, 11.4, 2.9);
            if (t >= 3) Dot(air, IsMono ? InkDim : Blue, 12.5, 2.0);
        }

        void DrawHurtOverlay(bool compact)
        {
            double ey = compact ? 3.85 : 3.05;
            // Subtle "> <" wince eyes
            Dot(gear, EyePrimary, 3.65, ey, 0.4, 0.35);
            Dot(gear, EyePrimary, 4.05, ey + 0.32, 0.45, 0.35);
            Dot(gear, EyePrimary, 3.65, ey + 0.64, 0.4, 0.35);

            Dot(gear, EyePrimary, 6.75, ey, 0.4, 0.35);
            Dot(gear, EyePrimary, 6.3, ey + 0.32, 0.45, 0.35);
            Dot(gear, EyePrimary, 6.75, ey + 0.64, 0.4, 0.35);

            if (hurtTicks >= 4)
            {
                Brush mark = IsMono ? InkBright : Amber;
                double ay = compact ? 0.0 : -1.9;
                Dot(air, mark, 5.2, ay, 0.6, 1.15);
                Dot(air, mark, 5.2, ay + 1.35, 0.6, 0.48);
            }
        }

        // ---- 5 New Antigravity-Native Reaction Scenes ----

        // Typing: animated mini keyboard under paws + bouncing "..." speech bubble
        void DrawTypingScene()
        {
            Brush board = IsMono ? MonoCaseBrush : SteelDark;
            Brush key = IsMono ? InkMid : Cloud;
            Brush activeKey = IsMono ? InkBright : GlassLit;
            Dot(gear, board, 1.4, 6.2, 8.2, 1.4);
            int tap = tick / 2 % 4;
            for (int i = 0; i < 4; i++)
            {
                bool down = i == tap;
                Dot(gear, down ? activeKey : key, 2.1 + i * 1.8, down ? 6.65 : 6.45, 1.1, 0.55);
            }
            // Little paws tapping alternately
            bool leftDown = tick % 4 < 2;
            Dot(gear, ArmLeftUpper, 1.6, leftDown ? 5.3 : 4.8, 0.65, 0.9);
            Dot(gear, ArmRightUpper, 8.7, leftDown ? 4.8 : 5.3, 0.65, 0.9);

            // Bouncing typing dots bubble snug on top-right
            double bx = 8.7, by = -0.9;
            Dot(air, IsMono ? MonoCaseBrush : Paper, bx, by, 4.2, 2.0);
            for (int d = 0; d < 3; d++)
            {
                double lift = ((tick / 3 + d) % 3 == 0) ? -0.3 : 0;
                Brush dotCol = d == 0 ? (IsMono ? InkBright : AgyGoldBrush)
                    : d == 1 ? (IsMono ? InkMid : AgyEmeraldBrush)
                    : (IsMono ? InkBright : GlassLit);
                Dot(air, dotCol, bx + 0.65 + d * 1.15, by + 0.72 + lift, 0.62, 0.62);
            }
        }

        // Terminal: dark shell window with ">_" prompt and streaming log lines
        void DrawTerminal()
        {
            double tx = -4.3;
            Dot(air, IsMono ? InkMid : SteelDark, tx, 1.7, 5.4, 6.4);
            Dot(air, IsMono ? MonoScreenBrush : DarkScreen, tx + 0.45, 2.2, 4.5, 5.4);
            // Tiny green/amber header dots
            Dot(air, IsMono ? InkBright : AgyCoralBrush, tx + 0.75, 2.45, 0.45, 0.45);
            Dot(air, IsMono ? InkMid : AgyGoldBrush, tx + 1.4, 2.45, 0.45, 0.45);
            Dot(air, IsMono ? InkDim : AgyEmeraldBrush, tx + 2.05, 2.45, 0.45, 0.45);
            // Prompt chevron ">"
            Brush prompt = IsMono ? InkBright : AgyEmeraldBrush;
            Dot(air, prompt, tx + 0.85, 3.5, 0.4, 0.4);
            Dot(air, prompt, tx + 1.25, 3.85, 0.4, 0.4);
            Dot(air, prompt, tx + 0.85, 4.2, 0.4, 0.4);
            // Scrolling output lines + blinking cursor
            int step = tick / 4;
            Dot(air, IsMono ? InkMid : Cloud, tx + 1.9, 3.7, 1.2 + (step % 3) * 0.55, 0.45);
            Dot(air, IsMono ? InkDim : AgySkyBrush, tx + 0.9, 5.1, 2.6, 0.42);
            Dot(air, IsMono ? InkMid : AgyGoldBrush, tx + 0.9, 6.0, 1.5 + ((step + 1) % 2) * 1.0, 0.42);
            if (tick % 6 < 3) Dot(air, prompt, tx + 3.6, 6.0, 0.6, 0.6);

            Dot(air, ArmLeftUpper, 0.6, 5.0, 1.6, 0.85);
        }

        // Browsing: floating pixel globe / viewport with scanning sweep
        void DrawBrowserGlobe()
        {
            double gx = 8.6, gy = -1.0;
            Brush ring = IsMono ? InkBright : GlassLit;
            Brush lat = IsMono ? InkMid : AgyBlueBrush;
            Shape(air, ring, gx, gy,
                ".###.",
                "#...#",
                "#...#",
                ".###.");
            Dot(air, lat, gx + 1, gy + 1.5, 3, 0.45);
            double sweep = 1.2 + Math.Round(Math.Sin(tick * 0.25) * 0.9);
            Dot(air, IsMono ? InkBright : AgyGoldBrush, gx + sweep, gy + 0.5, 0.65, 3.0);
        }

        public static int ResolveOrbCount(int activeSessions)
        {
            if (activeSessions <= 0) return 3;
            return Math.Min(8, activeSessions);
        }

        // Multitasking: juggling one glowing task orb per active session (2..8) tightly overhead
        void DrawMultitaskingJuggle()
        {
            // Raised juggling arms alternating
            bool phase = tick % 6 < 3;
            Dot(gear, ArmLeftUpper, 1.0, phase ? 3.5 : 4.2, 0.55, 1.0);
            Dot(gear, ArmLeftLower, 1.5, 4.4, 0.5, 0.6);
            Dot(gear, ArmRightLower, 9.45, phase ? 4.2 : 3.5, 0.55, 1.0);
            Dot(gear, ArmRightUpper, 8.95, 4.4, 0.5, 0.6);

            int count = Math.Max(2, ResolveOrbCount(activeSessionCount));
            double orbSize = count >= 6 ? 0.9 : 1.05;
            Brush[] orbColors = IsMono
                ? new[] { InkBright, InkMid }
                : new[] { AgyGoldBrush, AgyEmeraldBrush, GlassLit, AgyVioletBrush, AgyCoralBrush, AgyBlueBrush, AgyTealBrush, EyeWhite };

            for (int i = 0; i < count; i++)
            {
                double a = tick * 0.24 + i * (Math.PI * 2.0 / count);
                double ox = 5.1 + Math.Cos(a) * 3.9;
                double oy = -0.4 + Math.Sin(a) * 1.55;
                Dot(air, orbColors[i % orbColors.Length], ox, oy, orbSize, orbSize);
                // Trailing motion pixel
                double pa = a - 0.36;
                Dot(air, IsMono ? InkDim : AgyOrbitDim, 5.2 + Math.Cos(pa) * 3.9, -0.32 + Math.Sin(pa) * 1.55, 0.45, 0.45);
            }
        }

        // Background: chat finished, live server / daemon still humming calmly beside mascot
        void DrawBackgroundServer()
        {
            double sx = 9.0, sy = 0.6;
            Dot(air, IsMono ? MonoCaseBrush : Paper, sx, sy, 3.8, 4.6);
            Dot(air, IsMono ? InkMid : SteelDark, sx + 0.35, sy + 0.4, 3.1, 1.5);
            Dot(air, IsMono ? InkMid : SteelDark, sx + 0.35, sy + 2.5, 3.1, 1.5);
            // Pulsing live-server LEDs
            bool beat = tick % 10 < 5;
            Dot(air, beat ? (IsMono ? InkBright : AgyEmeraldBrush) : (IsMono ? InkDim : AgyTealBrush), sx + 0.8, sy + 0.85, 0.65, 0.65);
            Dot(air, !beat ? (IsMono ? InkBright : GlassLit) : (IsMono ? InkDim : AgyBlueBrush), sx + 0.8, sy + 2.95, 0.65, 0.65);
            Dot(air, IsMono ? InkBright : Cloud, sx + 1.9, sy + 1.0, 1.2, 0.35);
            Dot(air, IsMono ? InkMid : Cloud, sx + 1.9, sy + 3.1, 1.2, 0.35);
        }

        // Delegating: streaming dispatch packets into twin subagent worker cards
        void DrawDelegatingDispatch()
        {
            Dot(gear, ArmLeftUpper, 1.5, 4.8, 0.5, 1.0);
            Dot(gear, ArmLeftLower, 1.1, 5.4, 0.5, 0.5);
            Dot(gear, ArmRightUpper, 8.7, 4.2, 1.1, 0.65);

            double nx = 9.5;
            Brush frame = IsMono ? MonoCaseBrush : Paper;
            Brush slot = IsMono ? InkMid : SteelDark;
            for (int row = 0; row < 2; row++)
            {
                double ny = row == 0 ? 0.1 : 3.4;
                Dot(air, slot, nx, ny, 4.1, 2.6);
                Dot(air, frame, nx + 0.35, ny + 0.35, 3.4, 1.9);
                bool active = (tick / 4 % 2) == row;
                Brush badge = row == 0
                    ? (IsMono ? InkBright : AgyGoldBrush)
                    : (IsMono ? InkMid : AgyVioletBrush);
                Dot(air, badge, nx + 0.7, ny + 0.7, 0.65, 0.65);
                Dot(air, active ? (IsMono ? InkBright : GlassLit) : (IsMono ? InkDim : CloudDim), nx + 1.6, ny + 0.8, 1.5, 0.45);
                Dot(air, IsMono ? InkDim : AgyEmeraldBrush, nx + 0.7, ny + 1.55, 2.1, 0.38);
            }

            // Animated packet dot travelling from hand toward active subagent card
            int step = tick % 6;
            double frac = step / 5.0;
            bool upper = (tick / 6) % 2 == 0;
            double pxP = 8.9 + frac * 0.8;
            double pyP = 4.2 + (upper ? -2.6 : -0.1) * frac;
            Dot(air, IsMono ? InkBright : AgyGoldBrush, pxP, pyP, 0.65, 0.65);
        }

        // Error: glitch squint eyes + flashing Coral Red lightning bolt
        void DrawErrorGlitchFace()
        {
            Brush col = IsMono ? InkBright : EyeWhite;
            // Left dizzy ">", Right dizzy "<"
            Dot(gear, col, 3.55, 2.95, 0.45, 0.35);
            Dot(gear, col, 4.0, 3.3, 0.45, 0.35);
            Dot(gear, col, 3.55, 3.65, 0.45, 0.35);

            Dot(gear, col, 6.85, 2.95, 0.45, 0.35);
            Dot(gear, col, 6.4, 3.3, 0.45, 0.35);
            Dot(gear, col, 6.85, 3.65, 0.45, 0.35);
        }

        void DrawErrorLightning()
        {
            if (tick % 8 < 2) return;
            Brush bolt = IsMono ? InkBright : ErrorRedBrush;
            Brush core = IsMono ? InkMid : Spark;
            Shape(air, bolt, 4.3, -2.7,
                "..##",
                ".##.",
                "###.",
                ".##.",
                ".#..");
            Dot(air, core, 5.2, -1.1, 0.45, 0.45);
        }

        void DrawPressSparkle()
        {
            double dy = (6 - Math.Min(6, pressTicks)) * 0.16;
            Brush leftStar = IsMono ? InkBright : Spark;
            Brush rightStar = IsMono ? InkMid : GlassLit;
            // Left kinetic 4-point pixel star
            Dot(air, leftStar, 0.75, -1.55 - dy, 0.38, 1.08);
            Dot(air, leftStar, 0.40, -1.20 - dy, 1.08, 0.38);
            // Right kinetic 4-point pixel star (spaced clear of head & headphones)
            Dot(air, rightStar, 9.75, -1.65 - dy, 0.38, 1.08);
            Dot(air, rightStar, 9.40, -1.30 - dy, 1.08, 0.38);
            if (pressTicks >= 4)
            {
                Dot(air, IsMono ? InkMid : AgyGoldBrush, 1.65, -0.45 - dy * 0.5, 0.35, 0.35);
                Dot(air, IsMono ? InkBright : SparkHot, 8.85, -0.55 - dy * 0.5, 0.35, 0.35);
            }
        }

        void DrawEighthNote(Canvas layer, Brush fill, double x, double y)
        {
            Dot(layer, fill, x, y, 0.38, 1.25);
            Dot(layer, fill, x + 0.38, y, 0.55, 0.4);
            Dot(layer, fill, x - 0.32, y + 1.0, 0.72, 0.46);
        }

        void DrawDanceNotes()
        {
            int t = tick / 3 % 4;
            Brush leftCol = IsMono ? InkBright : AgyGoldBrush;
            Brush rightCol = IsMono ? InkMid : GlassLit;
            DrawEighthNote(air, leftCol, -0.2, 0.6 - t * 0.3);
            DrawEighthNote(air, rightCol, 10.1, 0.2 - ((t + 2) % 4) * 0.3);
        }

        void DrawHeadphones(bool compact)
        {
            double yBase = compact ? 1.4 : -0.45;
            Brush frameCol = IsMono ? InkMid : Steel;
            Brush cushionCol = IsMono ? MonoScreenBrush : Paper;
            Brush accentCol = IsMono ? InkBright : GlassLit;

            var mask = MascotCore.HeadphonesMask;
            for (int r = 0; r < mask.Length; r++)
            {
                string row = mask[r];
                for (int c = 0; c < row.Length; c++)
                {
                    char ch = row[c];
                    if (ch == '.') continue;
                    Brush fill = ch == 'A' ? accentCol : (ch == 'C' ? cushionCol : frameCol);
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

            Brush c1 = IsMono ? InkBright : GlassLit;
            Brush c2 = IsMono ? InkMid : AgyGoldBrush;

            // Left beamed double-note (♫) — kept clear of headphones
            double lx = compact ? -0.95 : -0.45;
            double ly = (compact ? 0.70 : -0.50) - lift1;
            Dot(air, c1, lx, ly, 1.75, 0.38);
            Dot(air, c1, lx, ly + 0.38, 0.38, 0.95);
            Dot(air, c1, lx + 1.37, ly + 0.38, 0.38, 0.95);
            Dot(air, c1, lx - 0.32, ly + 1.1, 0.72, 0.46);
            Dot(air, c1, lx + 1.05, ly + 1.1, 0.72, 0.46);

            // When Sleeping (compact), skip the right note so floating Zzz on the right never overlaps
            if (!compact)
                DrawEighthNote(air, c2, 9.9, -0.70 - lift2);
        }

        void DrawZzz()
        {
            int t = tick / 10 % 4;
            if (t >= 1) Shape(air, IsMono ? InkDim : CloudDim, 8.6, -1.1, "###", "..#", ".#.", "###");
            if (t >= 2) Shape(air, IsMono ? InkBright : GlassLit, 11.4, -2.5, "####", "..#.", ".#..", "####");
        }

        void DrawBang()
        {
            if (tick % 10 < 2) return;
            Brush b = IsMono ? InkBright : Amber;
            Dot(air, b, 5.0, -2.3, 1, 2.2);
            Dot(air, b, 5.0, 0.3, 1, 0.85);
        }

        void DrawQuestion()
        {
            if (tick % 16 < 2) return;
            Brush b = IsMono ? InkBright : GlassLit;
            Shape(air, b, 4.0, -2.3,
                ".##.",
                "...#",
                "..#.");
            Dot(air, b, 6.0, 0.5);
        }

        void DrawLowUsageFaceAndSweat(bool compact, bool shiftedLeft, bool drawMouth, double gx, double gy, bool closed)
        {
            double eyeShiftX = shiftedLeft ? -0.25 : 0.0;
            double eyeY = compact ? 4.15 : 3.45;
            double mouthY = compact ? 5.05 : 4.45;
            if (closed)
            {
                DrawShutEyes(3.85 + eyeShiftX, eyeY + 0.25, 6.25 + eyeShiftX, eyeY + 0.25);
            }
            else
            {
                Brush pupil = IsDark ? EyeDark : EyeWhite;
                Dot(gear, EyePrimary, 3.85 + eyeShiftX, eyeY, 0.92, 0.58);
                Dot(gear, EyePrimary, 6.25 + eyeShiftX, eyeY, 0.92, 0.58);
                DrawPupilDot(3.85 + eyeShiftX, eyeY, 0.92, 0.58, gx, gy, 0.30, 0.06, 0.05, pupil);
                DrawPupilDot(6.25 + eyeShiftX, eyeY, 0.92, 0.58, gx, gy, 0.30, 0.06, 0.05, pupil);
            }
            if (drawMouth && !compact)
                Dot(gear, EyePrimary, 5.15 + eyeShiftX, mouthY, 0.72, 0.25);

            // Falling pixel sweat drop on right temple (clear of headphones ear cups & headband)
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

            // Floating 1-bar blinking battery [■□□] + 5H / WK / 5+W indicator
            double bx = 8.4, by = 0.0;
            Brush shellCol = IsMono ? InkMid : Steel;
            Brush bgCol = IsMono ? MonoScreenBrush : Paper;
            Brush warnCol = IsMono ? InkBright : Amber;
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
                    Dot(gear, EyePrimary, 3.85, 3.7, 0.92, 0.30);
                    Dot(gear, EyePrimary, 6.25, 3.7, 0.92, 0.30);
                }
                Dot(gear, EyePrimary, 5.2, 4.55, 0.62, 0.24);
            }

            Dot(air, IsLight ? LightShadowBrush : AgyShadowBrush, 2.4, 8.75, 6.2, 0.4);

            // Empty blinking battery [□□□] with inner 'X'
            double bx = 8.2, by = 0.0;
            bool pulseOn = tick % 8 < 5;
            Brush rimCol = pulseOn ? (IsMono ? InkBright : ErrorRedBrush) : (IsMono ? InkDim : SteelDark);
            Brush bgCol = IsMono ? MonoScreenBrush : Paper;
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

            // Flipping pixel hourglass (waiting for quota reset) on top-left
            double hx = -1.5, hy = 0.4;
            Brush hCol = IsMono ? InkMid : Steel;
            Brush sandCol = IsMono ? InkBright : AgyGoldBrush;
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
            Brush col;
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

        static Brush Frozen(Color c)
        {
            var b = new SolidColorBrush(c);
            b.Freeze();
            return b;
        }
    }
}
