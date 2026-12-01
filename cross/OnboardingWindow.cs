using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace AgyPet
{
    // First-run guided walkthrough for AgyPet (macOS & Linux Avalonia).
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
        readonly MascotView previewMascot;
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

        static string PlatformLabel(string label)
        {
            return OperatingSystem.IsMacOS() ? label.Replace("Taskbar", "Dock") : label;
        }

        static IBrush Rgba(byte a, byte r, byte g, byte b)
        {
            return new SolidColorBrush(Color.FromArgb(a, r, g, b));
        }

        OnboardingWindow(PetWindow ownerPet, PetSettings settings)
        {
            this.ownerPet = ownerPet;
            this.settings = settings;

            Title = "Welcome to AgyPet";
            Width = 480;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            SystemDecorations = SystemDecorations.None;
            TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
            Background = Brushes.Transparent;
            Topmost = true;
            CanResize = false;

            var outer = new Border
            {
                Background = Rgba(0xF6, 0x15, 0x1B, 0x29),
                BorderBrush = Rgba(0x34, 0xF8, 0xFA, 0xFC),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(18),
                Padding = new Thickness(22, 20, 22, 20),
            };

            var root = new StackPanel();

            // Draggable header
            var header = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };
            header.PointerPressed += (s, e) =>
            {
                if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
                    try { BeginMoveDrag(e); } catch { }
            };

            var closeBtn = MakeButton("✕", false, () => FinishWalkthrough());
            closeBtn.Width = 28;
            closeBtn.Height = 26;
            closeBtn.Padding = new Thickness(0);
            DockPanel.SetDock(closeBtn, Dock.Right);
            header.Children.Add(closeBtn);

            stepBadge = new TextBlock
            {
                Foreground = PetTheme.FrozenRgb(0x60, 0xA5, 0xFA),
                FontSize = 11,
                FontWeight = FontWeight.SemiBold,
                FontFamily = PetTheme.UiFont,
                VerticalAlignment = VerticalAlignment.Center,
            };
            header.Children.Add(stepBadge);
            root.Children.Add(header);

            titleText = new TextBlock
            {
                Foreground = PetTheme.FrozenRgb(0xF8, 0xFA, 0xFC),
                FontSize = 17,
                FontWeight = FontWeight.SemiBold,
                FontFamily = PetTheme.UiFont,
                TextWrapping = TextWrapping.Wrap,
            };
            root.Children.Add(titleText);

            subtitleText = new TextBlock
            {
                Foreground = PetTheme.FrozenRgb(0x94, 0xA3, 0xB8),
                FontSize = 12,
                FontFamily = PetTheme.UiFont,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 4, 0, 14),
            };
            root.Children.Add(subtitleText);

            previewMascot = new MascotView(4.4, settings.Skin);
            previewMascot.HorizontalAlignment = HorizontalAlignment.Center;
            previewMascot.VerticalAlignment = VerticalAlignment.Center;
            previewCard = new Border
            {
                Background = Rgba(0x30, 0x0B, 0x0F, 0x19),
                BorderBrush = Rgba(0x22, 0xFF, 0xFF, 0xFF),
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

            var footer = new DockPanel();
            skipBtn = MakeButton("Skip", false, () => FinishWalkthrough());
            DockPanel.SetDock(skipBtn, Dock.Left);
            footer.Children.Add(skipBtn);

            var navRight = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = 8 };
            backBtn = MakeButton("Back", false, () => { if (stepIndex > 0) { stepIndex--; RenderStep(); } });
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
            stepBadge.Text = string.Format("STEP {0} OF {1} · AGYPET SETUP", stepIndex + 1, TotalSteps);
            backBtn.IsVisible = stepIndex > 0;
            skipBtn.IsVisible = stepIndex < TotalSteps - 1;
            nextBtn.Content = stepIndex == TotalSteps - 1 ? "Start Using AgyPet" : "Next →";

            previewCard.IsVisible = stepIndex == 0 || stepIndex == 3;
            previewMascot.SetSkin(settings.Skin);
            previewMascot.Mood = stepIndex == 3 ? MascotMood.Done : MascotMood.Idle;

            if (stepIndex == 0) RenderAppearanceStep();
            else if (stepIndex == 1) RenderPlacementStep();
            else if (stepIndex == 2) RenderBehaviorStep();
            else RenderFinishStep();
        }

        void RenderAppearanceStep()
        {
            titleText.Text = "Meet your Antigravity companion";
            subtitleText.Text = "Pick a pixel art skin and mascot size — you can preview it live right above.";

            bodyPanel.Children.Add(SectionLabel("Mascot Skin"));
            var skinGrid = new StackPanel { Margin = new Thickness(0, 4, 0, 12), Spacing = 6 };
            AddSkinOption(skinGrid, MascotCore.ClassicSkin, "Classic Official", "Vibrant Antigravity four-color gradient arch");
            AddSkinOption(skinGrid, MascotCore.DarkSkin, "Dark Remake", "Sleek obsidian & graphite monochrome arch");
            AddSkinOption(skinGrid, MascotCore.LightSkin, "Light Frost", "Crisp frosted silver-white arch with dark eyes");
            AddSkinOption(skinGrid, MascotCore.GeminiSkin, "Gemini Sparkle", "Google Gemini 4-point pixel sparkle star");
            bodyPanel.Children.Add(skinGrid);

            var sizeLabel = SectionLabel("Mascot Size · " + PetSettings.FormatSizeLabel(settings.PixelSize));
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
            slider.PropertyChanged += (s, e) =>
            {
                if (e.Property == Slider.ValueProperty)
                {
                    double val = PetSettings.ClampPixelSize(slider.Value);
                    sizeLabel.Text = "Mascot Size · " + PetSettings.FormatSizeLabel(val);
                    ownerPet.ApplyPixelSize(val, true);
                }
            };
            bodyPanel.Children.Add(slider);
        }

        void AddSkinOption(StackPanel parent, string skinId, string name, string desc)
        {
            bool selected = string.Equals(settings.Skin, skinId, StringComparison.OrdinalIgnoreCase);
            var row = new Border
            {
                Background = selected ? Rgba(0x36, 0x3B, 0x82, 0xF6) : Rgba(0x16, 0xFF, 0xFF, 0xFF),
                BorderBrush = selected ? PetTheme.FrozenRgb(0x60, 0xA5, 0xFA) : Rgba(0x20, 0xFF, 0xFF, 0xFF),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(12, 8, 12, 8),
                Cursor = new Cursor(StandardCursorType.Hand),
            };
            var sp = new StackPanel();
            sp.Children.Add(new TextBlock
            {
                Text = (selected ? "✓  " : "") + name,
                Foreground = PetTheme.FrozenRgb(0xF8, 0xFA, 0xFC),
                FontSize = 12.5,
                FontWeight = FontWeight.SemiBold,
                FontFamily = PetTheme.UiFont,
            });
            sp.Children.Add(new TextBlock
            {
                Text = desc,
                Foreground = PetTheme.FrozenRgb(0x94, 0xA3, 0xB8),
                FontSize = 11,
                FontFamily = PetTheme.UiFont,
                Margin = new Thickness(0, 2, 0, 0),
            });
            row.Child = sp;
            row.PointerPressed += (s, e) =>
            {
                ownerPet.ApplySkin(skinId);
                RenderStep();
            };
            parent.Children.Add(row);
        }

        void RenderPlacementStep()
        {
            titleText.Text = "Choose where Agy rests";
            subtitleText.Text = "Agy perches above your Antigravity chatbox while active, and glides to your chosen spot when away.";

            bodyPanel.Children.Add(SectionLabel("Location When Away / Minimized"));
            var awayCombo = new ComboBox { Margin = new Thickness(0, 6, 0, 12), HorizontalAlignment = HorizontalAlignment.Stretch };
            int awayIdx = 0;
            for (int i = 0; i < PetSettings.AwayLocations.Length; i++)
            {
                awayCombo.Items.Add(PlatformLabel(PetSettings.AwayLocations[i].Label));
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

            bodyPanel.Children.Add(SectionLabel("CLI Terminal Placement (agy CLI)"));
            var cliCombo = new ComboBox { Margin = new Thickness(0, 6, 0, 12), HorizontalAlignment = HorizontalAlignment.Stretch };
            int cliIdx = 0;
            for (int i = 0; i < PetSettings.CliLocations.Length; i++)
            {
                cliCombo.Items.Add(PlatformLabel(PetSettings.CliLocations[i].Label));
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

            bodyPanel.Children.Add(SectionLabel("Placement Transition Animation"));
            var transCombo = new ComboBox { Margin = new Thickness(0, 6, 0, 12), HorizontalAlignment = HorizontalAlignment.Stretch };
            int transIdx = 0;
            for (int i = 0; i < PetSettings.TransitionOptions.Length; i++)
            {
                transCombo.Items.Add(PetSettings.TransitionOptions[i].Label);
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

            bodyPanel.Children.Add(ToggleRow(PlatformLabel("Pin Above Taskbar"), "Keep Agy resting right above your " + (OperatingSystem.IsMacOS() ? "Dock" : "taskbar"), settings.PinAboveTaskbar, v => ownerPet.SetPinAboveTaskbar(v)));
            bodyPanel.Children.Add(ToggleRow("Lock Position", "Prevent accidental dragging of the mascot", settings.LockPosition, v => ownerPet.SetLockPosition(v)));
        }

        void RenderBehaviorStep()
        {
            titleText.Text = "Customize reactions & behavior";
            subtitleText.Text = "Tailor notifications, audio reactions, visibility, and startup preferences to match your workflow.";

            bodyPanel.Children.Add(ToggleRow("Show Hover Status Card", "Display live task progress & model info when hovering Agy", settings.ShowHoverCard, v => ownerPet.SetShowHoverCard(v)));
            bodyPanel.Children.Add(ToggleRow("Show Progress Chat Bubble (When Away)", "Pop up brief milestone bubbles when Antigravity finishes steps in the background", settings.ShowProgressBubble, v => ownerPet.SetShowProgressBubble(v)));
            bodyPanel.Children.Add(ToggleRow("Headphones (Music Notes)", "Put headphones on Agy and float music notes when audio plays", settings.Headphones, v => ownerPet.SetHeadphones(v)));
            bodyPanel.Children.Add(ToggleRow("Hide in Fullscreen Apps", "Automatically step aside during fullscreen videos or games", settings.HideInFullscreen, v => ownerPet.SetHideInFullscreen(v)));
            bodyPanel.Children.Add(ToggleRow("Hide When Antigravity Is Inactive", "Only appear while Antigravity is running", settings.HideWhenInactive, v => ownerPet.SetHideWhenInactive(v)));
            bodyPanel.Children.Add(ToggleRow("Auto-Switch to Gemini Skin in Gemini App", "Automatically wear the Gemini Sparkle skin when perched on the Gemini desktop app", settings.AutoGeminiSkin, v => ownerPet.SetAutoGeminiSkin(v)));
            bodyPanel.Children.Add(ToggleRow("Start at Login", "Launch AgyPet automatically when you sign in", settings.StartWithWindows, v => ownerPet.SetStartWithWindows(v)));
            bodyPanel.Children.Add(ToggleRow("Auto-Update", "Download and apply AgyPet updates automatically", settings.AutoUpdate, v => ownerPet.SetAutoUpdate(v)));
        }

        void RenderFinishStep()
        {
            titleText.Text = "You're all set!";
            subtitleText.Text = "Agy is ready to perch above your Antigravity chats and react in real time.";

            var tipCard = new Border
            {
                Background = Rgba(0x22, 0x3B, 0x82, 0xF6),
                BorderBrush = Rgba(0x44, 0x60, 0xA5, 0xFA),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14, 12, 14, 12),
            };
            var tipStack = new StackPanel();
            tipStack.Children.Add(new TextBlock
            {
                Text = "How to change settings anytime",
                Foreground = PetTheme.FrozenRgb(0x93, 0xC5, 0xFD),
                FontSize = 12.5,
                FontWeight = FontWeight.SemiBold,
                FontFamily = PetTheme.UiFont,
            });
            tipStack.Children.Add(new TextBlock
            {
                Text = "• On macOS: Click the monochrome AgyPet icon in your top Menu Bar to configure skins, placement, and toggles.\n• On Windows & Linux: Right-click the mascot (or system tray icon) anytime to open all settings.",
                Foreground = PetTheme.FrozenRgb(0xE2, 0xE8, 0xF0),
                FontSize = 11.8,
                FontFamily = PetTheme.UiFont,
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
                Foreground = PetTheme.FrozenRgb(0xCB, 0xD5, 0xE1),
                FontSize = 11.5,
                FontWeight = FontWeight.SemiBold,
                FontFamily = PetTheme.UiFont,
            };
        }

        static CheckBox ToggleRow(string title, string desc, bool initial, Action<bool> onChanged)
        {
            var sp = new StackPanel();
            sp.Children.Add(new TextBlock
            {
                Text = title,
                Foreground = PetTheme.FrozenRgb(0xF8, 0xFA, 0xFC),
                FontSize = 12,
                FontWeight = FontWeight.SemiBold,
                FontFamily = PetTheme.UiFont,
            });
            sp.Children.Add(new TextBlock
            {
                Text = desc,
                Foreground = PetTheme.FrozenRgb(0x94, 0xA3, 0xB8),
                FontSize = 10.8,
                FontFamily = PetTheme.UiFont,
                TextWrapping = TextWrapping.Wrap,
            });
            var cb = new CheckBox
            {
                IsChecked = initial,
                Content = sp,
                Margin = new Thickness(0, 0, 0, 8),
                Foreground = PetTheme.FrozenRgb(0xF8, 0xFA, 0xFC),
            };
            cb.IsCheckedChanged += (s, e) => onChanged(cb.IsChecked == true);
            return cb;
        }

        static Button MakeButton(string text, bool primary, Action onClick)
        {
            var btn = new Button
            {
                Content = text,
                Padding = new Thickness(14, 7, 14, 7),
                FontSize = 12,
                FontWeight = FontWeight.SemiBold,
                FontFamily = PetTheme.UiFont,
                Foreground = PetTheme.FrozenRgb(0xF8, 0xFA, 0xFC),
                Background = primary ? PetTheme.FrozenRgb(0x2E, 0x69, 0xE8) : PetTheme.FrozenRgb(0x25, 0x2B, 0x3B),
                BorderBrush = Rgba(0x28, 0xFF, 0xFF, 0xFF),
                BorderThickness = new Thickness(1),
                Cursor = new Cursor(StandardCursorType.Hand),
            };
            btn.Click += (s, e) => onClick();
            return btn;
        }
    }
}
