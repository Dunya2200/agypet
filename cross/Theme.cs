using System;
using System.IO;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace AgyPet
{
    // Website OKLCH hue-250 dark design tokens + zero-dependency PNG/WindowIcon generator for macOS & Linux.
    static class PetTheme
    {
        public static readonly FontFamily UiFont = new FontFamily("Plus Jakarta Sans, Inter, Segoe UI Variable, Noto Sans, sans-serif");

        public static IBrush FrozenRgb(byte r, byte g, byte b)
        {
            return new ImmutableSolidColorBrush(Color.FromRgb(r, g, b));
        }

        public static IBrush FrozenArgb(byte a, byte r, byte g, byte b)
        {
            return new ImmutableSolidColorBrush(Color.FromArgb(a, r, g, b));
        }

        public static readonly IBrush BgCanvas = FrozenRgb(0x12, 0x14, 0x1A);
        public static readonly IBrush BgRaised = FrozenRgb(0x1B, 0x1E, 0x26);
        public static readonly IBrush BgElevated = FrozenRgb(0x25, 0x29, 0x34);
        public static readonly IBrush BgPopover = FrozenArgb(0xF5, 0x24, 0x29, 0x34);
        public static readonly IBrush BgPillHover = FrozenArgb(0x14, 0xF4, 0xF6, 0xFA);

        public static readonly IBrush BorderSubtle = FrozenArgb(0x1C, 0xF5, 0xF7, 0xFC);
        public static readonly IBrush BorderStrong = FrozenArgb(0x30, 0xF5, 0xF7, 0xFC);

        public static readonly IBrush InkPrimary = FrozenRgb(0xF1, 0xF3, 0xF7);
        public static readonly IBrush InkSecondary = FrozenRgb(0xAD, 0xB4, 0xC2);
        public static readonly IBrush InkMuted = FrozenRgb(0x8C, 0x94, 0xA4);

        public static readonly IBrush AccentBlue = FrozenRgb(0x2E, 0x69, 0xE8);
        public static readonly IBrush AccentBlueHi = FrozenRgb(0x42, 0x7A, 0xF2);
        public static readonly IBrush AccentEmerald = FrozenRgb(0x47, 0xB8, 0x66);
        public static readonly IBrush AccentAmber = FrozenRgb(0xF5, 0x9E, 0x0B);

        public class SkinPalette
        {
            public IBrush PopoverBg;
            public IBrush CardBg;
            public IBrush InputBg;
            public IBrush ButtonBg;
            public IBrush BorderStrong;
            public IBrush BorderSubtle;
            public IBrush PillHover;
            public IBrush InkPrimary;
            public IBrush InkSecondary;
            public IBrush InkMuted;
            public IBrush Accent;
            public IBrush ProgressFill;
            public IBrush ActiveSliceFill;
        }

        static readonly SkinPalette DarkPalette = new SkinPalette
        {
            PopoverBg = BgPopover,
            CardBg = BgRaised,
            InputBg = BgCanvas,
            ButtonBg = BgElevated,
            BorderStrong = BorderStrong,
            BorderSubtle = BorderSubtle,
            PillHover = BgPillHover,
            InkPrimary = InkPrimary,
            InkSecondary = InkSecondary,
            InkMuted = InkMuted,
            Accent = FrozenRgb(0xE4, 0xE4, 0xE7),
            ProgressFill = FrozenRgb(0xF1, 0xF3, 0xF7),
            ActiveSliceFill = FrozenArgb(0x66, 0xE4, 0xE4, 0xE7),
        };

        static readonly SkinPalette LightPalette = new SkinPalette
        {
            PopoverBg = FrozenArgb(0xF4, 0xF8, 0xFA, 0xFC),
            CardBg = FrozenRgb(0xF8, 0xFA, 0xFC),
            InputBg = FrozenRgb(0xEF, 0xF3, 0xF8),
            ButtonBg = FrozenRgb(0xE4, 0xEA, 0xF2),
            BorderStrong = FrozenArgb(0x2A, 0x20, 0x21, 0x24),
            BorderSubtle = FrozenArgb(0x16, 0x20, 0x21, 0x24),
            PillHover = FrozenArgb(0x14, 0x20, 0x21, 0x24),
            InkPrimary = FrozenRgb(0x20, 0x21, 0x24),
            InkSecondary = FrozenRgb(0x4B, 0x55, 0x63),
            InkMuted = FrozenRgb(0x64, 0x74, 0x8B),
            Accent = FrozenRgb(0x31, 0x86, 0xFF),
            ProgressFill = FrozenRgb(0x31, 0x86, 0xFF),
            ActiveSliceFill = FrozenArgb(0x55, 0x31, 0x86, 0xFF),
        };

        static readonly SkinPalette ClassicPalette = new SkinPalette
        {
            // Vibrant Antigravity mesh tint matching Image 2 (gold -> coral -> green -> vivid blue behind frosted dark glass)
            PopoverBg = new LinearGradientBrush
            {
                StartPoint = new Avalonia.RelativePoint(0, 0, Avalonia.RelativeUnit.Relative),
                EndPoint = new Avalonia.RelativePoint(1, 1, Avalonia.RelativeUnit.Relative),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.FromArgb(0xF2, 0x1E, 0x2E, 0x24), 0.0),
                    new GradientStop(Color.FromArgb(0xF2, 0x16, 0x24, 0x42), 0.48),
                    new GradientStop(Color.FromArgb(0xF2, 0x2E, 0x1C, 0x2B), 1.0),
                },
            },
            CardBg = FrozenRgb(0x18, 0x1E, 0x2B),
            InputBg = FrozenRgb(0x11, 0x16, 0x22),
            ButtonBg = FrozenRgb(0x22, 0x2A, 0x3C),
            BorderStrong = FrozenArgb(0x3C, 0xF5, 0xF7, 0xFC),
            BorderSubtle = FrozenArgb(0x20, 0xF5, 0xF7, 0xFC),
            PillHover = FrozenArgb(0x22, 0xFF, 0xFF, 0xFF),
            InkPrimary = FrozenRgb(0xF8, 0xFA, 0xFC),
            InkSecondary = FrozenRgb(0xCB, 0xD5, 0xE1),
            InkMuted = FrozenRgb(0x94, 0xA3, 0xB8),
            Accent = FrozenRgb(0x38, 0xBD, 0xF8),
            ProgressFill = new LinearGradientBrush
            {
                StartPoint = new Avalonia.RelativePoint(0, 0, Avalonia.RelativeUnit.Relative),
                EndPoint = new Avalonia.RelativePoint(1, 0, Avalonia.RelativeUnit.Relative),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.FromRgb(0x00, 0xB9, 0x5C), 0.0),
                    new GradientStop(Color.FromRgb(0x31, 0x86, 0xFF), 1.0),
                },
            },
            ActiveSliceFill = FrozenArgb(0x77, 0x42, 0x7A, 0xF2),
        };

        static readonly SkinPalette GeminiPalette = new SkinPalette
        {
            PopoverBg = new LinearGradientBrush
            {
                StartPoint = new Avalonia.RelativePoint(0, 0, Avalonia.RelativeUnit.Relative),
                EndPoint = new Avalonia.RelativePoint(1, 1, Avalonia.RelativeUnit.Relative),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.FromArgb(0xF5, 0x10, 0x18, 0x30), 0.0),
                    new GradientStop(Color.FromArgb(0xF5, 0x16, 0x26, 0x4A), 0.55),
                    new GradientStop(Color.FromArgb(0xF5, 0x1E, 0x1E, 0x3E), 1.0),
                },
            },
            CardBg = FrozenRgb(0x10, 0x18, 0x2F),
            InputBg = FrozenRgb(0x0D, 0x14, 0x26),
            ButtonBg = FrozenRgb(0x1B, 0x2A, 0x4B),
            BorderStrong = FrozenArgb(0x46, 0x60, 0xA5, 0xFA),
            BorderSubtle = FrozenArgb(0x24, 0x60, 0xA5, 0xFA),
            PillHover = FrozenArgb(0x1E, 0x60, 0xA5, 0xFA),
            InkPrimary = FrozenRgb(0xF8, 0xFA, 0xFC),
            InkSecondary = FrozenRgb(0xCB, 0xD5, 0xE1),
            InkMuted = FrozenRgb(0x94, 0xA3, 0xB8),
            Accent = FrozenRgb(0x60, 0xA5, 0xFA),
            ProgressFill = new LinearGradientBrush
            {
                StartPoint = new Avalonia.RelativePoint(0, 0, Avalonia.RelativeUnit.Relative),
                EndPoint = new Avalonia.RelativePoint(1, 0, Avalonia.RelativeUnit.Relative),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.FromRgb(0xFA, 0x44, 0x41), 0.0),
                    new GradientStop(Color.FromRgb(0xF8, 0xBF, 0x12), 0.35),
                    new GradientStop(Color.FromRgb(0x12, 0xBA, 0x62), 0.65),
                    new GradientStop(Color.FromRgb(0x32, 0x87, 0xFE), 1.0),
                },
            },
            ActiveSliceFill = FrozenArgb(0x70, 0x32, 0x87, 0xFE),
        };

        public static SkinPalette ForSkin(string skin)
        {
            string norm = MascotCore.NormalizeSkin(skin);
            if (norm == MascotCore.DarkSkin) return DarkPalette;
            if (norm == MascotCore.LightSkin) return LightPalette;
            if (norm == MascotCore.GeminiSkin) return GeminiPalette;
            return ClassicPalette;
        }

        public static IBrush DotBrushForMood(MascotMood mood, bool darkSkin)
        {
            return DotBrushForMood(mood, darkSkin ? MascotCore.DarkSkin : MascotCore.ClassicSkin);
        }

        public static IBrush DotBrushForMood(MascotMood mood, string skin)
        {
            string norm = MascotCore.NormalizeSkin(skin);
            if (norm == MascotCore.DarkSkin)
            {
                if (mood == MascotMood.Idle || mood == MascotMood.Sleeping) return FrozenRgb(0x71, 0x71, 0x7A);
                return FrozenRgb(0xF1, 0xF3, 0xF7);
            }
            if (norm == MascotCore.LightSkin)
            {
                if (mood == MascotMood.Idle || mood == MascotMood.Sleeping) return FrozenRgb(0x94, 0xA3, 0xB8);
                if (mood == MascotMood.Done || mood == MascotMood.Background) return AccentEmerald;
                if (mood == MascotMood.LowUsage || mood == MascotMood.Alert) return AccentAmber;
                if (mood == MascotMood.QuotaExhausted || mood == MascotMood.Error) return FrozenRgb(0xEF, 0x44, 0x44);
                return FrozenRgb(0x20, 0x21, 0x24);
            }
            switch (mood)
            {
                case MascotMood.Done: return AccentEmerald;
                case MascotMood.QuotaExhausted:
                case MascotMood.Error: return FrozenRgb(0xEF, 0x44, 0x44);
                case MascotMood.Delegating: return FrozenRgb(0x8B, 0x5C, 0xF6);
                case MascotMood.LowUsage:
                case MascotMood.Alert: return AccentAmber;
                case MascotMood.Question: return FrozenRgb(0x38, 0xBD, 0xF8);
                case MascotMood.Listening:
                case MascotMood.Speaking: return FrozenRgb(0x22, 0xD3, 0xEE);
                case MascotMood.Sleeping:
                case MascotMood.Idle: return InkMuted;
                case MascotMood.Background: return AccentEmerald;
                case MascotMood.Multitasking: return AccentBlueHi;
                default: return AccentBlue;
            }
        }

        // Generates an in-memory 32x32 PNG of the official colorful Antigravity mascot icon
        // without relying on System.Drawing / libgdiplus on Linux or macOS.
        public static WindowIcon CreateMascotWindowIcon()
        {
            byte[] png = RenderMascotPng(32, false);
            return new WindowIcon(new MemoryStream(png));
        }

        // Generates a monochrome template PNG (36x36 @2x) of the plain Antigravity arch silhouette
        // for the macOS menu bar NSStatusItem.
        public static WindowIcon CreateMacMenuBarIcon()
        {
            byte[] png = RenderMacMenuBarPng(36);
            return new WindowIcon(new MemoryStream(png));
        }

        public static byte[] RenderMacMenuBarPng(int size)
        {
            byte[] rgba = new byte[size * size * 4];
            var mask = MascotCore.AgyArchMask;
            int rows = mask.Length;
            int cols = mask[0].Length;
            double padX = size * 0.08;
            double padY = size * 0.12;
            double cellW = (size - padX * 2.0) / cols;
            double cellH = (size - padY * 2.0) / rows;

            for (int r = 0; r < rows; r++)
            {
                string row = mask[r];
                for (int c = 0; c < row.Length; c++)
                {
                    if (row[c] != '#') continue;
                    int x0 = Math.Max(0, (int)Math.Floor(padX + c * cellW));
                    int x1 = Math.Min(size - 1, (int)Math.Ceiling(padX + (c + 1) * cellW) - 1);
                    int y0 = Math.Max(0, (int)Math.Floor(padY + r * cellH));
                    int y1 = Math.Min(size - 1, (int)Math.Ceiling(padY + (r + 1) * cellH) - 1);
                    for (int py = y0; py <= y1; py++)
                    {
                        for (int px = x0; px <= x1; px++)
                        {
                            int idx = (py * size + px) * 4;
                            rgba[idx] = 0;
                            rgba[idx + 1] = 0;
                            rgba[idx + 2] = 0;
                            rgba[idx + 3] = 255;
                        }
                    }
                }
            }

            return EncodeUncompressedPng(size, size, rgba);
        }

        public static byte[] RenderMascotPng(int size, bool darkSkin)
        {
            return RenderMascotPng(size, darkSkin ? MascotCore.DarkSkin : MascotCore.ClassicSkin);
        }

        public static byte[] RenderMascotPng(int size, string skin)
        {
            string norm = MascotCore.NormalizeSkin(skin);
            byte[] rgba = new byte[size * size * 4];
            var mask = MascotCore.AgyArchMask;
            int rows = mask.Length;
            int cols = mask[0].Length;
            double cellW = size / (double)cols;
            double cellH = (size - 4.0) / rows;
            double yOff = 2.0;

            for (int r = 0; r < rows; r++)
            {
                string row = mask[r];
                for (int c = 0; c < cols; c++)
                {
                    if (row[c] != '#') continue;
                    bool hasTop = r > 0 && mask[r - 1][c] == '#';
                    bool hasBottom = r + 1 < rows && mask[r + 1][c] == '#';
                    bool hasLeft = c > 0 && row[c - 1] == '#';
                    bool hasRight = c + 1 < cols && row[c + 1] == '#';
                    double u = cols > 1 ? c / (double)(cols - 1) : 0.5;
                    double v = rows > 1 ? r / (double)(rows - 1) : 0.5;
                    RgbColor rgb = norm == MascotCore.DarkSkin
                        ? MascotCore.DarkArchPixel(u, v, false, !hasTop, !hasLeft || !hasRight, !hasBottom)
                        : norm == MascotCore.LightSkin
                            ? MascotCore.LightArchPixel(u, v, false, !hasTop, !hasLeft || !hasRight, !hasBottom)
                            : MascotCore.OfficialArchPixel(u, v, false, !hasTop, !hasBottom && v >= 0.44 && v <= 0.72 && u >= 0.30 && u <= 0.70);

                    int x0 = Math.Max(0, (int)Math.Floor(c * cellW));
                    int x1 = Math.Min(size - 1, (int)Math.Ceiling((c + 1) * cellW) - 1);
                    int y0 = Math.Max(0, (int)Math.Floor(yOff + r * cellH));
                    int y1 = Math.Min(size - 1, (int)Math.Ceiling(yOff + (r + 1) * cellH) - 1);
                    for (int py = y0; py <= y1; py++)
                    {
                        for (int px = x0; px <= x1; px++)
                        {
                            int idx = (py * size + px) * 4;
                            rgba[idx] = rgb.R;
                            rgba[idx + 1] = rgb.G;
                            rgba[idx + 2] = rgb.B;
                            rgba[idx + 3] = 255;
                        }
                    }
                }
            }

            // Cute white eyeballs + dark pupils (inverted on Light Frost) so tray/app icon reads crisply
            bool inv = norm == MascotCore.LightSkin;
            byte er = inv ? (byte)11 : (byte)248;
            byte eg = inv ? (byte)18 : (byte)250;
            byte eb = inv ? (byte)32 : (byte)252;
            int eyeW = Math.Max(2, size / 11);
            int eyeH = Math.Max(2, size / 11);
            FillRect(rgba, size, (int)(size * 0.35), (int)(size * 0.35), eyeW, eyeH, er, eg, eb);
            FillRect(rgba, size, (int)(size * 0.56), (int)(size * 0.35), eyeW, eyeH, er, eg, eb);

            return EncodeUncompressedPng(size, size, rgba);
        }

        static void FillRect(byte[] rgba, int size, int rx, int ry, int rw, int rh, byte r, byte g, byte b)
        {
            for (int y = ry; y < Math.Min(size, ry + rh); y++)
            {
                for (int x = rx; x < Math.Min(size, rx + rw); x++)
                {
                    int idx = (y * size + x) * 4;
                    if (rgba[idx + 3] == 0) continue;
                    rgba[idx] = r;
                    rgba[idx + 1] = g;
                    rgba[idx + 2] = b;
                }
            }
        }

        static byte[] EncodeUncompressedPng(int w, int h, byte[] rgba)
        {
            int rawStride = 1 + w * 4;
            byte[] raw = new byte[rawStride * h];
            for (int y = 0; y < h; y++)
            {
                raw[y * rawStride] = 0; // Filter None
                Buffer.BlockCopy(rgba, y * w * 4, raw, y * rawStride + 1, w * 4);
            }

            // Uncompressed DEFLATE stream wrapped in zlib header + adler32
            int zlibLen = 2 + 5 + raw.Length + 4;
            byte[] idat = new byte[zlibLen];
            idat[0] = 0x78;
            idat[1] = 0x01;
            idat[2] = 0x01; // BFINAL=1, BTYPE=00 (no compression)
            int len = raw.Length;
            idat[3] = (byte)(len & 0xFF);
            idat[4] = (byte)((len >> 8) & 0xFF);
            idat[5] = (byte)(~len & 0xFF);
            idat[6] = (byte)((~len >> 8) & 0xFF);
            Buffer.BlockCopy(raw, 0, idat, 7, raw.Length);
            uint adler = Adler32(raw);
            WriteBe32(idat, 7 + raw.Length, adler);

            using (var ms = new MemoryStream())
            {
                ms.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, 0, 8);
                byte[] ihdr = new byte[13];
                WriteBe32(ihdr, 0, (uint)w);
                WriteBe32(ihdr, 4, (uint)h);
                ihdr[8] = 8; // bit depth
                ihdr[9] = 6; // RGBA
                WriteChunk(ms, "IHDR", ihdr);
                WriteChunk(ms, "IDAT", idat);
                WriteChunk(ms, "IEND", new byte[0]);
                return ms.ToArray();
            }
        }

        static void WriteChunk(MemoryStream ms, string type, byte[] data)
        {
            byte[] len = new byte[4];
            WriteBe32(len, 0, (uint)data.Length);
            ms.Write(len, 0, 4);
            byte[] tag = System.Text.Encoding.ASCII.GetBytes(type);
            ms.Write(tag, 0, 4);
            ms.Write(data, 0, data.Length);
            uint crc = Crc32(tag, data);
            WriteBe32(len, 0, crc);
            ms.Write(len, 0, 4);
        }

        static void WriteBe32(byte[] buf, int off, uint val)
        {
            buf[off] = (byte)((val >> 24) & 0xFF);
            buf[off + 1] = (byte)((val >> 16) & 0xFF);
            buf[off + 2] = (byte)((val >> 8) & 0xFF);
            buf[off + 3] = (byte)(val & 0xFF);
        }

        static uint Adler32(byte[] data)
        {
            uint a = 1, b = 0;
            for (int i = 0; i < data.Length; i++)
            {
                a = (a + data[i]) % 65521;
                b = (b + a) % 65521;
            }
            return (b << 16) | a;
        }

        static uint Crc32(byte[] tag, byte[] data)
        {
            uint crc = 0xFFFFFFFF;
            for (int i = 0; i < tag.Length; i++) crc = CrcByte(crc, tag[i]);
            for (int i = 0; i < data.Length; i++) crc = CrcByte(crc, data[i]);
            return crc ^ 0xFFFFFFFF;
        }

        static uint CrcByte(uint crc, byte b)
        {
            crc ^= b;
            for (int k = 0; k < 8; k++)
                crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320 : (crc >> 1);
            return crc;
        }
    }
}
