using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.IO.Compression;
using System.Reflection;

namespace AgyPet
{
    // Extracts and loads the website's bundled Plus Jakarta Sans font files (GZip-compressed in EXE) into WPF and WinForms.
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
                        string target = Path.Combine(dir, name);
                        using (var gz = asm.GetManifestResourceStream(name + ".gz"))
                        {
                            if (gz != null)
                            {
                                long expectedLen = -1;
                                if (gz.CanSeek && gz.Length >= 4)
                                {
                                    gz.Seek(-4, SeekOrigin.End);
                                    int b0 = gz.ReadByte(), b1 = gz.ReadByte(), b2 = gz.ReadByte(), b3 = gz.ReadByte();
                                    expectedLen = (uint)(b0 | (b1 << 8) | (b2 << 16) | (b3 << 24));
                                    gz.Seek(0, SeekOrigin.Begin);
                                }
                                if (expectedLen <= 0 || !File.Exists(target) || new FileInfo(target).Length != expectedLen)
                                {
                                    using (var dec = new GZipStream(gz, CompressionMode.Decompress))
                                    using (var fs = File.Create(target))
                                        dec.CopyTo(fs);
                                }
                                continue;
                            }
                        }

                        using (var s = asm.GetManifestResourceStream(name))
                        {
                            if (s == null) continue;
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

        // Applies website-matched dark/light WPF styles for ComboBox, ComboBoxItem, and CheckBox.
        public static void ApplyDialogControlStyles(System.Windows.ResourceDictionary resources, bool isLight = false)
        {
            if (resources == null) return;
            string bg = isLight ? "#EEF2F7" : "#13161F";
            string bgHover = isLight ? "#E2E8F0" : "#1B2030";
            string popupBg = isLight ? "#F8FAFC" : "#0D0F16";
            string border = isLight ? "#28202124" : "#2AFFFFFF";
            string borderHover = isLight ? "#44202124" : "#48FFFFFF";
            string fg = isLight ? "#202124" : "#F8FAFC";
            string muted = isLight ? "#64748B" : "#94A3B8";
            string accent = "#3186FF";
            string itemSel = isLight ? "#223186FF" : "#2A3186FF";

            string xaml = string.Format(@"
<ResourceDictionary xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                    xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
  <Style TargetType='ComboBoxItem'>
    <Setter Property='Foreground' Value='{0}'/>
    <Setter Property='Padding' Value='10,6'/>
    <Setter Property='Cursor' Value='Hand'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='ComboBoxItem'>
          <Border x:Name='Bd' Background='Transparent' CornerRadius='7' Padding='{{TemplateBinding Padding}}' Margin='2,1'>
            <ContentPresenter VerticalAlignment='Center'/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property='IsHighlighted' Value='True'>
              <Setter TargetName='Bd' Property='Background' Value='{1}'/>
            </Trigger>
            <Trigger Property='IsSelected' Value='True'>
              <Setter TargetName='Bd' Property='Background' Value='{2}'/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType='ComboBox'>
    <Setter Property='Foreground' Value='{0}'/>
    <Setter Property='Background' Value='{3}'/>
    <Setter Property='BorderBrush' Value='{4}'/>
    <Setter Property='BorderThickness' Value='1'/>
    <Setter Property='Padding' Value='10,7,28,7'/>
    <Setter Property='Cursor' Value='Hand'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='ComboBox'>
          <Grid>
            <ToggleButton x:Name='ToggleButton' Focusable='False'
                          IsChecked='{{Binding IsDropDownOpen, Mode=TwoWay, RelativeSource={{RelativeSource TemplatedParent}}}}'
                          ClickMode='Press'>
              <ToggleButton.Template>
                <ControlTemplate TargetType='ToggleButton'>
                  <Border x:Name='Box' Background='{3}' BorderBrush='{4}' BorderThickness='1' CornerRadius='9'>
                    <TextBlock Text='▾' Foreground='{5}' FontSize='11' HorizontalAlignment='Right' VerticalAlignment='Center' Margin='0,0,10,0'/>
                  </Border>
                  <ControlTemplate.Triggers>
                    <Trigger Property='IsMouseOver' Value='True'>
                      <Setter TargetName='Box' Property='Background' Value='{1}'/>
                      <Setter TargetName='Box' Property='BorderBrush' Value='{6}'/>
                    </Trigger>
                  </ControlTemplate.Triggers>
                </ControlTemplate>
              </ToggleButton.Template>
            </ToggleButton>
            <ContentPresenter IsHitTestVisible='False'
                              Content='{{TemplateBinding SelectionBoxItem}}'
                              ContentTemplate='{{TemplateBinding SelectionBoxItemTemplate}}'
                              Margin='11,7,28,7' VerticalAlignment='Center' HorizontalAlignment='Left'/>
            <Popup x:Name='Popup' Placement='Bottom' IsOpen='{{TemplateBinding IsDropDownOpen}}'
                   AllowsTransparency='True' Focusable='False' PopupAnimation='Fade'>
              <Border Margin='0,4,0,0' MinWidth='{{TemplateBinding ActualWidth}}' MaxHeight='240'
                      Background='{7}' BorderBrush='{6}' BorderThickness='1' CornerRadius='10' Padding='3'>
                <ScrollViewer VerticalScrollBarVisibility='Auto' HorizontalScrollBarVisibility='Disabled'>
                  <StackPanel IsItemsHost='True'/>
                </ScrollViewer>
              </Border>
            </Popup>
          </Grid>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType='CheckBox'>
    <Setter Property='Foreground' Value='{0}'/>
    <Setter Property='Cursor' Value='Hand'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='CheckBox'>
          <StackPanel Orientation='Horizontal' Background='Transparent'>
            <Border x:Name='CheckBoxBorder' Width='17' Height='17' CornerRadius='5'
                    Background='{3}' BorderBrush='{6}' BorderThickness='1'
                    VerticalAlignment='Top' Margin='0,2,10,0'>
              <TextBlock x:Name='CheckGlyph' Text='✓' Foreground='#FFFFFF' FontSize='11' FontWeight='Bold'
                         HorizontalAlignment='Center' VerticalAlignment='Center' Visibility='Collapsed'/>
            </Border>
            <ContentPresenter VerticalAlignment='Top'/>
          </StackPanel>
          <ControlTemplate.Triggers>
            <Trigger Property='IsChecked' Value='True'>
              <Setter TargetName='CheckBoxBorder' Property='Background' Value='{8}'/>
              <Setter TargetName='CheckBoxBorder' Property='BorderBrush' Value='{8}'/>
              <Setter TargetName='CheckGlyph' Property='Visibility' Value='Visible'/>
            </Trigger>
            <Trigger Property='IsMouseOver' Value='True'>
              <Setter TargetName='CheckBoxBorder' Property='BorderBrush' Value='{8}'/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>
</ResourceDictionary>", fg, bgHover, itemSel, bg, border, muted, borderHover, popupBg, accent);

            try
            {
                var parsed = (System.Windows.ResourceDictionary)System.Windows.Markup.XamlReader.Parse(xaml);
                resources.MergedDictionaries.Add(parsed);
            }
            catch { }
        }
    }
}
