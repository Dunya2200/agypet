using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace AgyPet
{
    // First-run guided walkthrough for AgyPet (Windows WPF).
    // Walks new users through Skin, Size, Placement, and Behavior settings with a live mascot preview.
    class OnboardingWindow : Window
    {
        static OnboardingWindow activeInstance;

        readonly PetWindow ownerPet;
        readonly PetSettings settings;
        readonly TextBlock stepBadge;
        readonly TextBlock titleText;
        readonly TextBlock subtitleText;
        readonly StackPanel bodyPanel;
        readonly Button backBtn;
        readonly Button nextBtn;
        readonly Button skipBtn;
        readonly Mascot previewMascot;
        readonly Border previewCard;

        int stepIndex;
        const int TotalSteps = 4;

        public static void ShowOnce(PetWindow ownerPet, PetSettings settings)
        {
            if (activeInstance != null)
            {
                activeInstance.Activate();
                return;
            }
            var win = new OnboardingWindow(ownerPet, settings);
            activeInstance = win;
            win.Closed += (s, e) => { if (activeInstance == win) activeInstance = null; };
            win.Show();
        }

        OnboardingWindow(PetWindow ownerPet, PetSettings settings)
        {
            this.ownerPet = ownerPet;
            this.settings = settings;

            Title = L.T("ob.window_title");
            FontFamily = ThemeFonts.WpfFont;
            Width = 480;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            ResizeMode = ResizeMode.NoResize;

            var cardBg = new SolidColorBrush(Color.FromArgb(0xF6, 0x07, 0x07, 0x08));
            cardBg.Freeze();
            var borderBrush = new SolidColorBrush(Color.FromArgb(0x30, 0xF8, 0xFA, 0xFC));
            borderBrush.Freeze();

            var logoRainbow = new LinearGradientBrush(new GradientStopCollection
            {
                new GradientStop(Color.FromRgb(0xFA, 0x44, 0x41), 0.00),
                new GradientStop(Color.FromRgb(0xF8, 0xBF, 0x12), 0.34),
                new GradientStop(Color.FromRgb(0x12, 0xBA, 0x62), 0.68),
                new GradientStop(Color.FromRgb(0x32, 0x87, 0xFE), 1.00),
            }, new Point(0, 0.5), new Point(1, 0.5));
            logoRainbow.Freeze();

            var outer = new Border
            {
                Background = cardBg,
                BorderBrush = borderBrush,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(16),
                Padding = new Thickness(22, 18, 22, 20),
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    BlurRadius = 26,
                    ShadowDepth = 6,
                    Direction = 270,
                    Color = Colors.Black,
                    Opacity = 0.54,
                },
            };

            var root = new StackPanel();

            // Draggable header
            var header = new DockPanel { Margin = new Thickness(0, 0, 0, 10), Cursor = Cursors.SizeAll };
            header.MouseLeftButtonDown += (s, e) => { try { DragMove(); } catch { } };

            var closeBtn = MakeButton("✕", false, () => FinishWalkthrough());
            closeBtn.Width = 28;
            closeBtn.Height = 26;
            closeBtn.Padding = new Thickness(0);
            DockPanel.SetDock(closeBtn, Dock.Right);
            header.Children.Add(closeBtn);

            stepBadge = new TextBlock
            {
                Foreground = BrushHex(0x60, 0xA5, 0xFA),
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center,
            };
            header.Children.Add(stepBadge);
            root.Children.Add(new Border
            {
                Height = 3,
                Margin = new Thickness(-22, -18, -22, 14),
                CornerRadius = new CornerRadius(15, 15, 0, 0),
                Background = logoRainbow,
            });
            root.Children.Add(header);

            titleText = new TextBlock
            {
                Foreground = BrushHex(0xF8, 0xFA, 0xFC),
                FontSize = 17,
                FontWeight = FontWeights.SemiBold,
                TextWrapping = TextWrapping.Wrap,
            };
            root.Children.Add(titleText);

            subtitleText = new TextBlock
            {
                Foreground = BrushHex(0x94, 0xA3, 0xB8),
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 4, 0, 14),
            };
            root.Children.Add(subtitleText);

            // Live mascot preview strip (shown on Step 0 & Step 3)
            previewMascot = new Mascot(4.4, settings.Skin);
            previewMascot.HorizontalAlignment = HorizontalAlignment.Center;
            previewMascot.VerticalAlignment = VerticalAlignment.Center;
            previewCard = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0x28, 0x0B, 0x0F, 0x19)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(0x22, 0xFF, 0xFF, 0xFF)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(12, 10, 12, 10),
                Margin = new Thickness(0, 0, 0, 14),
                Height = 76,
                Child = previewMascot,
            };
            root.Children.Add(previewCard);

            bodyPanel = new StackPanel { Margin = new Thickness(0, 0, 0, 16) };
            root.Children.Add(bodyPanel);

            // Footer controls
            var footer = new DockPanel();
            skipBtn = MakeButton("Skip", false, () => FinishWalkthrough());
            DockPanel.SetDock(skipBtn, Dock.Left);
            footer.Children.Add(skipBtn);

            var navRight = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            backBtn = MakeButton("Back", false, () => { if (stepIndex > 0) { stepIndex--; RenderStep(); } });
            backBtn.Margin = new Thickness(0, 0, 8, 0);
            nextBtn = MakeButton("Next →", true, () =>
            {
                if (stepIndex < TotalSteps - 1)
                {
                    stepIndex++;
                    RenderStep();
                }
                else
                {
                    FinishWalkthrough();
                }
            });
            navRight.Children.Add(backBtn);
            navRight.Children.Add(nextBtn);
            footer.Children.Add(navRight);
            root.Children.Add(footer);

            outer.Child = root;
            Content = outer;

            RenderStep();
        }

        void RenderStep()
        {
            bodyPanel.Children.Clear();
            Title = L.T("ob.window_title");
            stepBadge.Text = L.F("ob.step_badge", stepIndex + 1, TotalSteps);
            backBtn.Content = L.T("ob.back");
            skipBtn.Content = L.T("ob.skip");
            backBtn.Visibility = stepIndex > 0 ? Visibility.Visible : Visibility.Collapsed;
            skipBtn.Visibility = stepIndex < TotalSteps - 1 ? Visibility.Visible : Visibility.Collapsed;
            nextBtn.Content = stepIndex == TotalSteps - 1 ? L.T("ob.finish") : L.T("ob.next");

            previewCard.Visibility = (stepIndex == 0 || stepIndex == 3) ? Visibility.Visible : Visibility.Collapsed;
            previewMascot.SetSkin(settings.Skin);
            previewMascot.Mood = stepIndex == 3 ? MascotMood.Done : MascotMood.Idle;

            if (stepIndex == 0) RenderAppearanceStep();
            else if (stepIndex == 1) RenderPlacementStep();
            else if (stepIndex == 2) RenderBehaviorStep();
            else RenderFinishStep();
        }

        void RenderAppearanceStep()
        {
            titleText.Text = L.T("ob.step0.title");
            subtitleText.Text = L.T("ob.step0.sub");

            bodyPanel.Children.Add(SectionLabel(L.T("ob.section.language")));
            var langCombo = new ComboBox { Margin = new Thickness(0, 4, 0, 10), Height = 28 };
            int langIdx = 0;
            for (int i = 0; i < L.LanguageOptions.Length; i++)
            {
                langCombo.Items.Add(L.LanguageOptionLabel(L.LanguageOptions[i].Id));
                if (L.LanguageOptions[i].Id == settings.Language) langIdx = i;
            }
            langCombo.SelectedIndex = langIdx;
            langCombo.SelectionChanged += (s, e) =>
            {
                int idx = langCombo.SelectedIndex;
                if (idx >= 0 && idx < L.LanguageOptions.Length)
                {
                    string nextLang = L.LanguageOptions[idx].Id;
                    if (nextLang != settings.Language)
                    {
                        ownerPet.SetLanguage(nextLang);
                        RenderStep();
                    }
                }
            };
            bodyPanel.Children.Add(langCombo);

            bodyPanel.Children.Add(SectionLabel(L.T("ob.section.skin")));
            var skinGrid = new StackPanel { Margin = new Thickness(0, 4, 0, 10) };
            AddSkinOption(skinGrid, Mascot.ClassicSkin, L.T("ob.skin.classic.name"), L.T("ob.skin.classic.desc"));
            AddSkinOption(skinGrid, Mascot.DarkSkin, L.T("ob.skin.dark.name"), L.T("ob.skin.dark.desc"));
            AddSkinOption(skinGrid, Mascot.LightSkin, L.T("ob.skin.light.name"), L.T("ob.skin.light.desc"));
            AddSkinOption(skinGrid, Mascot.GeminiSkin, L.T("ob.skin.gemini.name"), L.T("ob.skin.gemini.desc"));
            bodyPanel.Children.Add(skinGrid);

            var sizeLabel = SectionLabel(L.F("ob.section.size", PetSettings.FormatSizeLabel(settings.PixelSize)));
            bodyPanel.Children.Add(sizeLabel);
            var slider = new Slider
            {
                Minimum = PetSettings.MinPixelSize,
                Maximum = PetSettings.MaxPixelSize,
                Value = settings.PixelSize,
                TickFrequency = 0.2,
                IsSnapToTickEnabled = true,
                Margin = new Thickness(0, 6, 0, 4),
            };
            slider.ValueChanged += (s, e) =>
            {
                double val = PetSettings.ClampPixelSize(e.NewValue);
                sizeLabel.Text = L.F("ob.section.size", PetSettings.FormatSizeLabel(val));
                ownerPet.ApplyPixelSize(val, true);
            };
            bodyPanel.Children.Add(slider);
        }

        void AddSkinOption(StackPanel parent, string skinId, string name, string desc)
        {
            bool selected = string.Equals(settings.Skin, skinId, StringComparison.OrdinalIgnoreCase);
            var row = new Border
            {
                Background = selected ? new SolidColorBrush(Color.FromArgb(0x36, 0x3B, 0x82, 0xF6)) : new SolidColorBrush(Color.FromArgb(0x16, 0xFF, 0xFF, 0xFF)),
                BorderBrush = selected ? BrushHex(0x60, 0xA5, 0xFA) : new SolidColorBrush(Color.FromArgb(0x20, 0xFF, 0xFF, 0xFF)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(12, 8, 12, 8),
                Margin = new Thickness(0, 0, 0, 6),
                Cursor = Cursors.Hand,
            };
            var sp = new StackPanel();
            sp.Children.Add(new TextBlock
            {
                Text = (selected ? "✓  " : "") + name,
                Foreground = BrushHex(0xF8, 0xFA, 0xFC),
                FontSize = 12.5,
                FontWeight = FontWeights.SemiBold,
            });
            sp.Children.Add(new TextBlock
            {
                Text = desc,
                Foreground = BrushHex(0x94, 0xA3, 0xB8),
                FontSize = 11,
                Margin = new Thickness(0, 2, 0, 0),
            });
            row.Child = sp;
            row.MouseLeftButtonDown += (s, e) =>
            {
                ownerPet.ApplySkin(skinId);
                RenderStep();
            };
            parent.Children.Add(row);
        }

        void RenderPlacementStep()
        {
            titleText.Text = L.T("ob.step1.title");
            subtitleText.Text = L.T("ob.step1.sub");

            bodyPanel.Children.Add(SectionLabel(L.T("ob.section.away")));
            var awayCombo = new ComboBox { Margin = new Thickness(0, 6, 0, 12), Height = 30 };
            int awayIdx = 0;
            for (int i = 0; i < PetSettings.AwayLocations.Length; i++)
            {
                awayCombo.Items.Add(L.AwayLocationLabel(PetSettings.AwayLocations[i].Id, false));
                if (PetSettings.AwayLocations[i].Id == settings.MinimizedCorner) awayIdx = i;
            }
            awayCombo.SelectedIndex = awayIdx;
            awayCombo.SelectionChanged += (s, e) =>
            {
                int idx = awayCombo.SelectedIndex;
                if (idx >= 0 && idx < PetSettings.AwayLocations.Length)
                    ownerPet.SetMinimizedCorner(PetSettings.AwayLocations[idx].Id);
            };
            bodyPanel.Children.Add(awayCombo);

            bodyPanel.Children.Add(SectionLabel(L.T("ob.section.cli")));
            var cliCombo = new ComboBox { Margin = new Thickness(0, 6, 0, 12), Height = 30 };
            int cliIdx = 0;
            for (int i = 0; i < PetSettings.CliLocations.Length; i++)
            {
                cliCombo.Items.Add(L.CliLocationLabel(PetSettings.CliLocations[i].Id, false));
                if (PetSettings.CliLocations[i].Id == settings.CliPlacement) cliIdx = i;
            }
            cliCombo.SelectedIndex = cliIdx;
            cliCombo.SelectionChanged += (s, e) =>
            {
                int idx = cliCombo.SelectedIndex;
                if (idx >= 0 && idx < PetSettings.CliLocations.Length)
                    ownerPet.SetCliPlacement(PetSettings.CliLocations[idx].Id);
            };
            bodyPanel.Children.Add(cliCombo);

            bodyPanel.Children.Add(SectionLabel(L.T("ob.section.trans")));
            var transCombo = new ComboBox { Margin = new Thickness(0, 6, 0, 12), Height = 30 };
            int transIdx = 0;
            for (int i = 0; i < PetSettings.TransitionOptions.Length; i++)
            {
                transCombo.Items.Add(L.TransitionLabel(PetSettings.TransitionOptions[i].Id));
                if (PetSettings.TransitionOptions[i].Id == settings.TransitionStyle) transIdx = i;
            }
            transCombo.SelectedIndex = transIdx;
            transCombo.SelectionChanged += (s, e) =>
            {
                int idx = transCombo.SelectedIndex;
                if (idx >= 0 && idx < PetSettings.TransitionOptions.Length)
                    ownerPet.SetTransitionStyle(PetSettings.TransitionOptions[idx].Id);
            };
            bodyPanel.Children.Add(transCombo);

            bodyPanel.Children.Add(ToggleRow(L.T("ob.toggle.pin.title"), L.T("ob.toggle.pin.desc"), settings.PinAboveTaskbar, v => ownerPet.SetPinAboveTaskbar(v)));
            bodyPanel.Children.Add(ToggleRow(L.T("ob.toggle.lock.title"), L.T("ob.toggle.lock.desc"), settings.LockPosition, v => ownerPet.SetLockPosition(v)));
        }

        void RenderBehaviorStep()
        {
            titleText.Text = L.T("ob.step2.title");
            subtitleText.Text = L.T("ob.step2.sub");

            bodyPanel.Children.Add(ToggleRow(L.T("ob.toggle.hover.title"), L.T("ob.toggle.hover.desc"), settings.ShowHoverCard, v => ownerPet.SetShowHoverCard(v)));
            bodyPanel.Children.Add(ToggleRow(L.T("ob.toggle.bubble.title"), L.T("ob.toggle.bubble.desc"), settings.ShowProgressBubble, v => ownerPet.SetShowProgressBubble(v)));
            bodyPanel.Children.Add(ToggleRow(L.T("ob.toggle.headphones.title"), L.T("ob.toggle.headphones.desc"), settings.Headphones, v => ownerPet.SetHeadphones(v)));
            bodyPanel.Children.Add(ToggleRow(L.T("ob.toggle.fullscreen.title"), L.T("ob.toggle.fullscreen.desc"), settings.HideInFullscreen, v => ownerPet.SetHideInFullscreen(v)));
            bodyPanel.Children.Add(ToggleRow(L.T("ob.toggle.inactive.title"), L.T("ob.toggle.inactive.desc"), settings.HideWhenInactive, v => ownerPet.SetHideWhenInactive(v)));
            bodyPanel.Children.Add(ToggleRow(L.T("ob.toggle.autogemini.title"), L.T("ob.toggle.autogemini.desc"), settings.AutoGeminiSkin, v => ownerPet.SetAutoGeminiSkin(v)));
            bodyPanel.Children.Add(ToggleRow(L.T("ob.toggle.startup.win.title"), L.T("ob.toggle.startup.desc"), settings.StartWithWindows, v => ownerPet.SetStartWithWindows(v)));
            bodyPanel.Children.Add(ToggleRow(L.T("ob.toggle.autoupdate.title"), L.T("ob.toggle.autoupdate.desc"), settings.AutoUpdate, v => ownerPet.SetAutoUpdate(v)));
        }

        void RenderFinishStep()
        {
            titleText.Text = L.T("ob.step3.title");
            subtitleText.Text = L.T("ob.step3.sub");

            var tipCard = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0x22, 0x3B, 0x82, 0xF6)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(0x44, 0x60, 0xA5, 0xFA)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14, 12, 14, 12),
            };
            var tipStack = new StackPanel();
            tipStack.Children.Add(new TextBlock
            {
                Text = L.T("ob.tip.title"),
                Foreground = BrushHex(0x93, 0xC5, 0xFD),
                FontSize = 12.5,
                FontWeight = FontWeights.SemiBold,
            });
            tipStack.Children.Add(new TextBlock
            {
                Text = L.T("ob.tip.body"),
                Foreground = BrushHex(0xE2, 0xE8, 0xF0),
                FontSize = 11.8,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 6, 0, 0),
            });
            tipCard.Child = tipStack;
            bodyPanel.Children.Add(tipCard);
        }

        void FinishWalkthrough()
        {
            settings.HasCompletedOnboarding = true;
            settings.Save();
            Close();
        }

        static TextBlock SectionLabel(string text)
        {
            return new TextBlock
            {
                Text = text,
                Foreground = BrushHex(0xCB, 0xD5, 0xE1),
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
            };
        }

        static CheckBox ToggleRow(string title, string desc, bool initial, Action<bool> onChanged)
        {
            var sp = new StackPanel();
            sp.Children.Add(new TextBlock
            {
                Text = title,
                Foreground = BrushHex(0xF8, 0xFA, 0xFC),
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
            });
            sp.Children.Add(new TextBlock
            {
                Text = desc,
                Foreground = BrushHex(0x94, 0xA3, 0xB8),
                FontSize = 10.8,
                TextWrapping = TextWrapping.Wrap,
            });
            var cb = new CheckBox
            {
                IsChecked = initial,
                Content = sp,
                Margin = new Thickness(0, 0, 0, 8),
                Foreground = BrushHex(0xF8, 0xFA, 0xFC),
            };
            cb.Checked += (s, e) => onChanged(true);
            cb.Unchecked += (s, e) => onChanged(false);
            return cb;
        }

        static Button MakeButton(string text, bool primary, Action onClick)
        {
            var bg = primary ? BrushHex(0x31, 0x86, 0xFF) : BrushHex(0x13, 0x16, 0x1F);
            var border = new SolidColorBrush(Color.FromArgb(0x28, 0xFF, 0xFF, 0xFF));
            border.Freeze();
            var btn = new Button
            {
                Content = text,
                Padding = new Thickness(16, 7, 16, 7),
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                FontFamily = ThemeFonts.WpfFont,
                Foreground = BrushHex(0xF8, 0xFA, 0xFC),
                Background = bg,
                BorderBrush = border,
                BorderThickness = new Thickness(primary ? 0 : 1),
                Cursor = Cursors.Hand,
            };
            var res = new Style(typeof(Border));
            res.Setters.Add(new Setter(Border.CornerRadiusProperty, new CornerRadius(999)));
            btn.Resources[typeof(Border)] = res;
            btn.Click += (s, e) => onClick();
            return btn;
        }

        static Brush BrushHex(byte r, byte g, byte b)
        {
            var br = new SolidColorBrush(Color.FromRgb(r, g, b));
            br.Freeze();
            return br;
        }
    }
}
