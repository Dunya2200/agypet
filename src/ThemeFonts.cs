using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Reflection;

namespace AgyPet
{
    // Extracts and loads the website's bundled Plus Jakarta Sans font files into WPF and WinForms.
    static class ThemeFonts
    {
        static readonly string[] FontNames =
        {
            "PlusJakartaSans-Regular.ttf",
            "PlusJakartaSans-Medium.ttf",
            "PlusJakartaSans-SemiBold.ttf",
            "PlusJakartaSans-Bold.ttf",
        };

        static string extractedDir;
        static System.Windows.Media.FontFamily cachedWpfFont;
        static PrivateFontCollection winFormsCollection;
        static readonly object FontLock = new object();

        static string EnsureFontsExtracted()
        {
            if (!string.IsNullOrEmpty(extractedDir)) return extractedDir;
            lock (FontLock)
            {
                if (!string.IsNullOrEmpty(extractedDir)) return extractedDir;
                string dir = Path.Combine(PetSettings.DataDir, "fonts");
                try
                {
                    Directory.CreateDirectory(dir);
                    var asm = Assembly.GetExecutingAssembly();
                    foreach (string name in FontNames)
                    {
                        using (var s = asm.GetManifestResourceStream(name))
                        {
                            if (s == null) continue;
                            string target = Path.Combine(dir, name);
                            if (!File.Exists(target) || new FileInfo(target).Length != s.Length)
                            {
                                using (var fs = File.Create(target))
                                    s.CopyTo(fs);
                            }
                        }
                    }
                    extractedDir = dir;
                }
                catch
                {
                    extractedDir = dir;
                }
                return extractedDir;
            }
        }

        public static System.Windows.Media.FontFamily WpfFont
        {
            get
            {
                if (cachedWpfFont != null) return cachedWpfFont;
                try
                {
                    string dir = EnsureFontsExtracted();
                    if (File.Exists(Path.Combine(dir, FontNames[0])))
                    {
                        string uriStr = dir.TrimEnd('\\', '/') + "/";
                        cachedWpfFont = new System.Windows.Media.FontFamily(new Uri(uriStr), "./#Plus Jakarta Sans");
                        return cachedWpfFont;
                    }
                }
                catch { }
                cachedWpfFont = new System.Windows.Media.FontFamily("Plus Jakarta Sans, Segoe UI Variable, Segoe UI");
                return cachedWpfFont;
            }
        }

        public static Font CreateWinFormsFont(float sizePt, FontStyle style = FontStyle.Regular)
        {
            try
            {
                string dir = EnsureFontsExtracted();
                string regularPath = Path.Combine(dir, "PlusJakartaSans-Regular.ttf");
                string mediumPath = Path.Combine(dir, "PlusJakartaSans-Medium.ttf");
                if (File.Exists(mediumPath) || File.Exists(regularPath))
                {
                    lock (FontLock)
                    {
                        if (winFormsCollection == null)
                        {
                            winFormsCollection = new PrivateFontCollection();
                            foreach (string name in FontNames)
                            {
                                string p = Path.Combine(dir, name);
                                if (File.Exists(p))
                                {
                                    try { winFormsCollection.AddFontFile(p); } catch { }
                                }
                            }
                        }
                        if (winFormsCollection.Families.Length > 0)
                            return new Font(winFormsCollection.Families[0], sizePt, style);
                    }
                }
            }
            catch { }

            foreach (string name in new[] { "Plus Jakarta Sans", "Segoe UI Variable Text", "Segoe UI" })
            {
                try
                {
                    var f = new Font(name, sizePt, style);
                    if (string.Equals(f.FontFamily.Name, name, StringComparison.OrdinalIgnoreCase))
                        return f;
                    f.Dispose();
                }
                catch { }
            }
            return new Font(SystemFonts.MenuFont != null ? SystemFonts.MenuFont.FontFamily : FontFamily.GenericSansSerif, sizePt, style);
        }
    }
}
