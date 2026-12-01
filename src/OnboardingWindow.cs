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

            Title = "Welcome to AgyPet";
            Width = 480;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            ResizeMode = ResizeMode.NoResize;

            var cardBg = new LinearGradientBrush(Color.FromRgb(0x14, 0x1A, 0x29), Color.FromRgb(0x18, 0x16, 0x22), 45);
            cardBg.Freeze();
            var borderBrush = new SolidColorBrush(Color.FromArgb(0x30, 0xF8, 0xFA, 0xFC));
            borderBrush.Freeze();

            var outer = new Border
            {
                Background = cardBg,
                BorderBrush = borderBrush,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(18),
                Padding = new Thickness(22, 20, 22, 20),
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
            stepBadge.Text = string.Format("STEP {0} OF {1} · AGYPET SETUP", stepIndex + 1, TotalSteps);
            backBtn.Visibility = stepIndex > 0 ? Visibility.Visible : Visibility.Collapsed;
            skipBtn.Visibility = stepIndex < TotalSteps - 1 ? Visibility.Visible : Visibility.Collapsed;
            nextBtn.Content = stepIndex == TotalSteps - 1 ? "Start Using AgyPet" : "Next →";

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
            titleText.Text = "Meet your Antigravity companion";
            subtitleText.Text = "Pick a pixel art skin and mascot size — you can preview it live right above.";

            bodyPanel.Children.Add(SectionLabel("Mascot Skin"));
            var skinGrid = new StackPanel { Margin = new Thickness(0, 4, 0, 12) };
            AddSkinOption(skinGrid, Mascot.ClassicSkin, "Classic Official", "Vibrant Antigravity four-color gradient arch");
            AddSkinOption(skinGrid, Mascot.DarkSkin, "Dark Remake", "Sleek obsidian & graphite monochrome arch");
            AddSkinOption(skinGrid, Mascot.LightSkin, "Light Frost", "Crisp frosted silver-white arch with dark eyes");
            AddSkinOption(skinGrid, Mascot.GeminiSkin, "Gemini Sparkle", "Google Gemini 4-point pixel sparkle star");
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
            slider.ValueChanged += (s, e) =>
            {
                double val = PetSettings.ClampPixelSize(e.NewValue);
                sizeLabel.Text = "Mascot Size · " + PetSettings.FormatSizeLabel(val);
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
            titleText.Text = "Choose where Agy rests";
            subtitleText.Text = "Agy perches above your Antigravity chatbox while active, and glides to your chosen spot when away.";

            bodyPanel.Children.Add(SectionLabel("Location When Away / Minimized"));
            var awayCombo = new ComboBox { Margin = new Thickness(0, 6, 0, 12), Height = 30 };
            int awayIdx = 0;
            for (int i = 0; i < PetSettings.AwayLocations.Length; i++)
            {
                awayCombo.Items.Add(PetSettings.AwayLocations[i].Label);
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
            var cliCombo = new ComboBox { Margin = new Thickness(0, 6, 0, 12), Height = 30 };
            int cliIdx = 0;
            for (int i = 0; i < PetSettings.CliLocations.Length; i++)
            {
                cliCombo.Items.Add(PetSettings.CliLocations[i].Label);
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
            var transCombo = new ComboBox { Margin = new Thickness(0, 6, 0, 12), Height = 30 };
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

            bodyPanel.Children.Add(ToggleRow("Pin Above Taskbar", "Keep Agy resting right above your taskbar", settings.PinAboveTaskbar, v => ownerPet.SetPinAboveTaskbar(v)));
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
            bodyPanel.Children.Add(ToggleRow("Start With Windows", "Launch AgyPet automatically when you sign in", settings.StartWithWindows, v => ownerPet.SetStartWithWindows(v)));
            bodyPanel.Children.Add(ToggleRow("Auto-Update", "Download and apply AgyPet updates automatically", settings.AutoUpdate, v => ownerPet.SetAutoUpdate(v)));
        }

        void RenderFinishStep()
        {
            titleText.Text = "You're all set!";
            subtitleText.Text = "Agy is ready to perch above your Antigravity chats and react in real time.";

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
                Text = "How to change settings anytime",
                Foreground = BrushHex(0x93, 0xC5, 0xFD),
                FontSize = 12.5,
                FontWeight = FontWeights.SemiBold,
            });
            tipStack.Children.Add(new TextBlock
            {
                Text = "• On Windows & Linux: Right-click the mascot (or click the system tray icon) to open all settings, skins, and previews.\n• On macOS: Use the monochrome AgyPet icon in your top Menu Bar to configure everything cleanly.",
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
            var btn = new Button
            {
                Content = text,
                Padding = new Thickness(14, 7, 14, 7),
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                Foreground = BrushHex(0xF8, 0xFA, 0xFC),
                Background = primary ? BrushHex(0x2E, 0x69, 0xE8) : BrushHex(0x25, 0x2B, 0x3B),
                BorderBrush = new SolidColorBrush(Color.FromArgb(0x28, 0xFF, 0xFF, 0xFF)),
                BorderThickness = new Thickness(1),
                Cursor = Cursors.Hand,
            };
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
