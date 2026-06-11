using System.IO;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ClosedXML.Excel;
using MigraDoc.Rendering;
using MdDoc   = MigraDoc.DocumentObjectModel;
using MdColor = MigraDoc.DocumentObjectModel.Color;
using MdTable = MigraDoc.DocumentObjectModel.Tables;

namespace CommunicationStyles
{
    public partial class MainWindow : Window
    {
        // ─── Assertiveness rows ────────────────────────────────────────────────
        private static readonly (string Left, string Right)[] AssertRows =
        [
            ("Quiet",            "Talkative"),
            ("Slow to Decide",   "Fast to Decide"),
            ("Going Along",      "Taking Charge"),
            ("Supportive",       "Challenging"),
            ("Compliant",        "Dominant"),
            ("Deliberate",       "Fast to Decide"),
            ("Asking Questions", "Making Statements"),
            ("Cooperative",      "Competitive"),
            ("Avoiding Risks",   "Taking Risks"),
            ("Slow, Studied",    "Fast-Paced"),
            ("Cautious",         "Carefree"),
            ("Indulgent",        "Firm"),
            ("Nonassertive",     "Assertive"),
            ("Mellow",           "Matter-of-fact"),
            ("Reserved",         "Outgoing"),
        ];

        // ─── Responsiveness rows ───────────────────────────────────────────────
        private static readonly (string Left, string Right)[] RespRows =
        [
            ("Closed",        "Open"),
            ("Deliberate",    "Impulsive"),
            ("Using Facts",   "Using Opinions"),
            ("Formal",        "Informal"),
            ("Unemotional",   "Emotional"),
            ("Hard to know",  "Easy to know"),
            ("Cool",          "Warm"),
            ("Calm",          "Excitable"),
            ("Poker-faced",   "Animated"),
            ("Task-oriented", "People-oriented"),
            ("Cautious",      "Spontaneous"),
            ("Nonresponsive", "Responsive"),
            ("Serious",       "Humorous"),
            ("Methodical",    "Impulsive"),
            ("Intense",       "Lighthearted"),
        ];

        private readonly int[] _assertAnswers = new int[15];
        private readonly int[] _respAnswers   = new int[15];
        private readonly RadioButton[][] _assertRadios = new RadioButton[15][];
        private readonly RadioButton[][] _respRadios   = new RadioButton[15][];

        // ─── Theme state ───────────────────────────────────────────────────────
        private bool _isDarkMode = true;

        public MainWindow()
        {
            InitializeComponent();

            // Ensure the window never exceeds the usable screen area so the
            // title bar and window controls are always visible on first open.
            var workArea = SystemParameters.WorkArea;
            if (Height > workArea.Height)
                Height = workArea.Height;
            MaxHeight = workArea.Height;

            Array.Fill(_assertAnswers, -1);
            Array.Fill(_respAnswers,   -1);
            BuildQuestionGrid(AssertGrid, AssertRows, _assertRadios, "A", "#E74C3C");
            BuildQuestionGrid(RespGrid,   RespRows,   _respRadios,   "R", "#3498DB");
        }

        // ──────────────────────────────────────────────────────────────────────
        //  Theme Toggle
        // ──────────────────────────────────────────────────────────────────────
        private void ThemeToggle_Click(object sender, RoutedEventArgs e)
        {
            _isDarkMode = !_isDarkMode;
            ApplyTheme(_isDarkMode);
            ThemeToggleBtn.Content = _isDarkMode ? "☀ Light Mode" : "🌙 Dark Mode";
        }

        private void ApplyTheme(bool dark)
        {
            var res = Resources;
            if (dark)
            {
                // Dark palette
                res["AppBackground"]  = new SolidColorBrush(Color.FromRgb(0x1A, 0x1A, 0x2E));
                res["CardBg"]         = new SolidColorBrush(Color.FromRgb(0x16, 0x21, 0x3E));
                res["RowEvenBg"]      = new SolidColorBrush(Color.FromArgb(50, 255, 255, 255));
                res["RowOddBg"]       = new SolidColorBrush(Color.FromArgb(15, 255, 255, 255));
                res["RowBorder"]      = new SolidColorBrush(Color.FromArgb(25, 255, 255, 255));
                res["LabelLeft"]       = new SolidColorBrush(Color.FromRgb(0xF5, 0xCB, 0xA7));
                res["LabelRight"]      = new SolidColorBrush(Color.FromRgb(0xA9, 0xDF, 0xBF));
                res["PageText"]        = new SolidColorBrush(Color.FromRgb(0xD6, 0xEA, 0xF8));
                res["ResultCardText"]  = new SolidColorBrush(Color.FromRgb(0xD6, 0xEA, 0xF8));
                res["ResultLabelText"] = new SolidColorBrush(Color.FromRgb(0xAE, 0xD6, 0xF1));
                res["SeparatorBrush"]  = new SolidColorBrush(Color.FromRgb(0x2C, 0x3E, 0x7A));

                var bgGrad = new LinearGradientBrush { StartPoint = new System.Windows.Point(0,0), EndPoint = new System.Windows.Point(1,1) };
                bgGrad.GradientStops.Add(new GradientStop(Color.FromRgb(0x1A,0x1A,0x2E), 0));
                bgGrad.GradientStops.Add(new GradientStop(Color.FromRgb(0x16,0x21,0x3E), 0.5));
                bgGrad.GradientStops.Add(new GradientStop(Color.FromRgb(0x0F,0x34,0x60), 1));
                res["BackgroundGradient"] = bgGrad;

                var cardGrad = new LinearGradientBrush { StartPoint = new System.Windows.Point(0,0), EndPoint = new System.Windows.Point(0,1) };
                cardGrad.GradientStops.Add(new GradientStop(Color.FromRgb(0x16,0x21,0x3E), 0));
                cardGrad.GradientStops.Add(new GradientStop(Color.FromRgb(0x0F,0x34,0x60), 1));
                res["CardGradient"] = cardGrad;

                RootGrid.Background = bgGrad;
            }
            else
            {
                // Light palette
                res["AppBackground"]  = new SolidColorBrush(Color.FromRgb(0xF0, 0xF4, 0xFF));
                res["CardBg"]         = new SolidColorBrush(Colors.White);
                res["RowEvenBg"]      = new SolidColorBrush(Color.FromArgb(30, 0, 0, 0));
                res["RowOddBg"]       = new SolidColorBrush(Color.FromArgb(8, 0, 0, 0));
                res["RowBorder"]      = new SolidColorBrush(Color.FromArgb(20, 0, 0, 0));
                res["LabelLeft"]       = new SolidColorBrush(Color.FromRgb(0x7B, 0x34, 0x1E));
                res["LabelRight"]      = new SolidColorBrush(Color.FromRgb(0x1A, 0x53, 0x36));
                res["PageText"]        = new SolidColorBrush(Color.FromRgb(0x1A, 0x1A, 0x2E));
                res["RowBorder"]       = new SolidColorBrush(Color.FromRgb(0xCC, 0xD4, 0xE8));
                res["ResultCardText"]  = new SolidColorBrush(Color.FromRgb(0x1A, 0x1A, 0x2E));
                res["ResultLabelText"] = new SolidColorBrush(Color.FromRgb(0x2C, 0x3E, 0x7A));
                res["SeparatorBrush"]  = new SolidColorBrush(Color.FromRgb(0xCC, 0xD4, 0xE8));

                var bgGrad = new LinearGradientBrush { StartPoint = new System.Windows.Point(0,0), EndPoint = new System.Windows.Point(1,1) };
                bgGrad.GradientStops.Add(new GradientStop(Color.FromRgb(0xE8, 0xEE, 0xFF), 0));
                bgGrad.GradientStops.Add(new GradientStop(Color.FromRgb(0xF5, 0xF7, 0xFF), 0.5));
                bgGrad.GradientStops.Add(new GradientStop(Color.FromRgb(0xFF, 0xFF, 0xFF), 1));
                res["BackgroundGradient"] = bgGrad;

                var cardGrad = new LinearGradientBrush { StartPoint = new System.Windows.Point(0,0), EndPoint = new System.Windows.Point(0,1) };
                cardGrad.GradientStops.Add(new GradientStop(Colors.White, 0));
                cardGrad.GradientStops.Add(new GradientStop(Color.FromRgb(0xEE, 0xF3, 0xFF), 1));
                res["CardGradient"] = cardGrad;

                RootGrid.Background = bgGrad;
            }

            // Refresh all row backgrounds
            RefreshRowBackgrounds(AssertGrid, _isDarkMode);
            RefreshRowBackgrounds(RespGrid,   _isDarkMode);
        }

        private static void RefreshRowBackgrounds(Grid host, bool dark)
        {
            foreach (UIElement child in host.Children)
            {
                if (child is Border bg && Grid.GetColumnSpan(bg) == 6 && bg.Child == null)
                {
                    int row = Grid.GetRow(bg);
                    int dataRow = row - 1; // row 0 is header
                    if (dataRow < 0) continue;
                    if (dark)
                    {
                        bg.Background = dataRow % 2 == 0
                            ? new SolidColorBrush(Color.FromArgb(50, 255, 255, 255))
                            : new SolidColorBrush(Color.FromArgb(15, 255, 255, 255));
                        bg.BorderBrush = new SolidColorBrush(Color.FromArgb(25, 255, 255, 255));
                    }
                    else
                    {
                        bg.Background = dataRow % 2 == 0
                            ? new SolidColorBrush(Color.FromArgb(30, 0, 0, 0))
                            : new SolidColorBrush(Color.FromArgb(8, 0, 0, 0));
                        bg.BorderBrush = new SolidColorBrush(Color.FromArgb(20, 0, 0, 0));
                    }
                }
            }
        }

        // ──────────────────────────────────────────────────────────────────────
        //  Grid builder
        // ──────────────────────────────────────────────────────────────────────
        private static void BuildQuestionGrid(
            Grid host,
            (string Left, string Right)[] rows,
            RadioButton[][] radioStorage,
            string groupPrefix,
            string accentHex)
        {
            for (int i = 0; i < rows.Length; i++)
            {
                host.RowDefinitions.Add(new RowDefinition { Height = new GridLength(50) });
                int rowIdx = i + 1;

                // Row background strip
                var bg = new Border
                {
                    Background = i % 2 == 0
                        ? new SolidColorBrush(Color.FromArgb(50, 255, 255, 255))
                        : new SolidColorBrush(Color.FromArgb(15, 255, 255, 255)),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(25, 255, 255, 255)),
                    BorderThickness = new Thickness(0, 0, 0, 1),
                    CornerRadius = new CornerRadius(6)
                };
                Grid.SetRow(bg, rowIdx);
                Grid.SetColumnSpan(bg, 6);
                host.Children.Add(bg);

                // Left label
                var lblLeft = new TextBlock
                {
                    Text = rows[i].Left,
                    Style = (Style)Application.Current.MainWindow.FindResource("AssertRowLabel")
                };
                Grid.SetRow(lblLeft, rowIdx);
                Grid.SetColumn(lblLeft, 0);
                host.Children.Add(lblLeft);

                // Fancy pill radio buttons 1-4
                radioStorage[i] = new RadioButton[4];
                for (int col = 1; col <= 4; col++)
                {
                    var rb = new RadioButton
                    {
                        GroupName = $"{groupPrefix}_Row{i}",
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        Tag = col
                    };
                    // Swap: red accent → blue selected glow; blue accent → red selected glow
                    string selectedHex = accentHex == "#E74C3C" ? "#3498DB" : "#E74C3C";
                    rb.Template = BuildFancyRadioTemplate(accentHex, selectedHex, col.ToString());
                    Grid.SetRow(rb, rowIdx);
                    Grid.SetColumn(rb, col);
                    host.Children.Add(rb);
                    radioStorage[i][col - 1] = rb;
                }

                // Right label
                var lblRight = new TextBlock
                {
                    Text = rows[i].Right,
                    Style = (Style)Application.Current.MainWindow.FindResource("AssertRowLabelRight")
                };
                Grid.SetRow(lblRight, rowIdx);
                Grid.SetColumn(lblRight, 5);
                host.Children.Add(lblRight);
            }
        }

        // ──────────────────────────────────────────────────────────────────────
        //  Square Tile Radio Button Template
        //  Unselected: accent border + subtle tinted bg, accent number
        //  Selected:   white fill, selectedColor border + number + glow
        // ──────────────────────────────────────────────────────────────────────
        private static ControlTemplate BuildFancyRadioTemplate(string accentHex, string selectedHex, string label)
        {
            var accent        = (Color)ColorConverter.ConvertFromString(accentHex);
            var selected      = (Color)ColorConverter.ConvertFromString(selectedHex);
            var accentBrush   = new SolidColorBrush(accent);
            var selectedBrush = new SolidColorBrush(selected);
            var unselFill     = new SolidColorBrush(Color.FromArgb(30, accent.R, accent.G, accent.B));
            var selFill       = new SolidColorBrush(Colors.White);

            // ── Named border element ────────────────────────────────
            var tile = new FrameworkElementFactory(typeof(Border));
            tile.Name = "Tile";
            tile.SetValue(Border.WidthProperty,           42.0);
            tile.SetValue(Border.HeightProperty,          38.0);
            tile.SetValue(Border.CornerRadiusProperty,    new CornerRadius(8));
            tile.SetValue(Border.BorderThicknessProperty, new Thickness(2));
            tile.SetValue(Border.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            tile.SetValue(Border.VerticalAlignmentProperty,   VerticalAlignment.Center);
            tile.SetValue(Border.CursorProperty, System.Windows.Input.Cursors.Hand);

            // ── Number label ──────────────────────────────────────
            var numText = new FrameworkElementFactory(typeof(TextBlock));
            numText.Name = "Num";
            numText.SetValue(TextBlock.TextProperty,                label);
            numText.SetValue(TextBlock.FontSizeProperty,            15.0);
            numText.SetValue(TextBlock.FontWeightProperty,          FontWeights.Bold);
            numText.SetValue(TextBlock.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            numText.SetValue(TextBlock.VerticalAlignmentProperty,   VerticalAlignment.Center);
            tile.AppendChild(numText);

            // ── Template with named-element triggers ─────────────────
            var template = new ControlTemplate(typeof(RadioButton));
            template.VisualTree = tile;

            // Unchecked (default) trigger — accent border, tinted bg, accent number
            var uncheckedTrigger = new Trigger { Property = RadioButton.IsCheckedProperty, Value = false };
            uncheckedTrigger.Setters.Add(new Setter(Border.BackgroundProperty,  unselFill,   "Tile"));
            uncheckedTrigger.Setters.Add(new Setter(Border.BorderBrushProperty, accentBrush, "Tile"));
            uncheckedTrigger.Setters.Add(new Setter(Border.EffectProperty,      null,         "Tile"));
            uncheckedTrigger.Setters.Add(new Setter(TextBlock.ForegroundProperty, accentBrush, "Num"));
            template.Triggers.Add(uncheckedTrigger);

            // Checked trigger — white fill, selected-color border + glow, selected-color number
            var checkedTrigger = new Trigger { Property = RadioButton.IsCheckedProperty, Value = true };
            checkedTrigger.Setters.Add(new Setter(Border.BackgroundProperty,   selFill,       "Tile"));
            checkedTrigger.Setters.Add(new Setter(Border.BorderBrushProperty,  selectedBrush, "Tile"));
            checkedTrigger.Setters.Add(new Setter(Border.EffectProperty,
                new DropShadowEffect { Color = selected, BlurRadius = 14, Opacity = 0.9, ShadowDepth = 0 }, "Tile"));
            checkedTrigger.Setters.Add(new Setter(TextBlock.ForegroundProperty, selectedBrush, "Num"));
            template.Triggers.Add(checkedTrigger);

            return template;
        }

        // ──────────────────────────────────────────────────────────────────────
        //  Navigation
        // ──────────────────────────────────────────────────────────────────────
        private void ShowPage(Grid page)
        {
            PageInstructions.Visibility   = Visibility.Collapsed;
            PageAssertiveness.Visibility  = Visibility.Collapsed;
            PageResponsiveness.Visibility = Visibility.Collapsed;
            PageResults.Visibility        = Visibility.Collapsed;
            page.Visibility               = Visibility.Visible;
        }

        private void StartAssessment_Click(object sender, RoutedEventArgs e)
            => ShowPage(PageAssertiveness);

        private void BackToInstructions_Click(object sender, RoutedEventArgs e)
            => ShowPage(PageInstructions);

        private void BackToAssertiveness_Click(object sender, RoutedEventArgs e)
            => ShowPage(PageAssertiveness);

        private void GoToResponsiveness_Click(object sender, RoutedEventArgs e)
        {
            if (!AllAnswered(_assertRadios))
            {
                MessageBox.Show("Please answer all rows before continuing.",
                    "Incomplete", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            ShowPage(PageResponsiveness);
        }

        private void CalculateResults_Click(object sender, RoutedEventArgs e)
        {
            if (!AllAnswered(_respRadios))
            {
                MessageBox.Show("Please answer all rows before continuing.",
                    "Incomplete", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double assertScore = ComputeScore(_assertRadios);
            double respScore   = ComputeScore(_respRadios);
            double combined    = (assertScore + respScore) / 2.0;

            string style = DetermineStyle(assertScore, respScore);
            string desc  = GetStyleDescription(style);

            AssertScoreLabel.Text    = assertScore.ToString("0.00");
            RespScoreLabel.Text      = respScore.ToString("0.00");
            CombinedScoreLabel.Text  = combined.ToString("0.00");
            AssertScoreLabel2.Text   = assertScore.ToString("0.00");
            RespScoreLabel2.Text     = respScore.ToString("0.00");
            ResultStyleLabel.Text    = style;
            StyleDescLabel.Text      = desc;

            // Score bars (max score = 4.0, bar max width = 228)
            const double barMaxWidth = 228;
            AssertBar.Width = (assertScore - 1.0) / 3.0 * barMaxWidth;
            RespBar.Width   = (respScore   - 1.0) / 3.0 * barMaxWidth;

            // Style detail labels
            var (emoji, tagline, specialist, want, focus, quote) = GetStyleDetails(style);
            StyleEmojiLabel.Text      = emoji;
            StyleNameLabel.Text       = style;
            StyleTaglineLabel.Text    = tagline;
            StyleSpecialistLabel.Text = specialist;
            StyleWantLabel.Text       = want;
            StyleFocusLabel.Text      = focus;
            StyleQuoteLabel.Text      = quote;

            // Style-colored banner
            StyleBannerBorder.Background = style switch
            {
                "Analytical" => new SolidColorBrush(Color.FromRgb(27,  130,  50)),
                "Driver"     => new SolidColorBrush(Color.FromRgb(196, 40,   40)),
                "Amiable"    => new SolidColorBrush(Color.FromRgb(25,  100, 200)),
                "Expressive" => new SolidColorBrush(Color.FromRgb(220, 120,   0)),
                _            => new SolidColorBrush(Color.FromRgb(40,   55, 140))
            };

            ResultHeaderBorder.Background = style switch
            {
                "Analytical" => new LinearGradientBrush(
                    new GradientStopCollection {
                        new GradientStop(Color.FromRgb(27, 94, 32), 0),
                        new GradientStop(Color.FromRgb(46, 125, 50), 1) },
                    new System.Windows.Point(0, 0), new System.Windows.Point(1, 0)),
                "Driver" => new LinearGradientBrush(
                    new GradientStopCollection {
                        new GradientStop(Color.FromRgb(183, 28, 28), 0),
                        new GradientStop(Color.FromRgb(211, 47, 47), 1) },
                    new System.Windows.Point(0, 0), new System.Windows.Point(1, 0)),
                "Amiable" => new LinearGradientBrush(
                    new GradientStopCollection {
                        new GradientStop(Color.FromRgb(13, 71, 161), 0),
                        new GradientStop(Color.FromRgb(25, 100, 200), 1) },
                    new System.Windows.Point(0, 0), new System.Windows.Point(1, 0)),
                "Expressive" => new LinearGradientBrush(
                    new GradientStopCollection {
                        new GradientStop(Color.FromRgb(230, 81, 0), 0),
                        new GradientStop(Color.FromRgb(245, 124, 0), 1) },
                    new System.Windows.Point(0, 0), new System.Windows.Point(1, 0)),
                _ => new SolidColorBrush(Color.FromRgb(40, 55, 140))
            };

            DrawChart(assertScore, respScore, _isDarkMode);
            BuildCounterpartTable(style);
            ShowPage(PageResults);
        }

        // ──────────────────────────────────────────────────────────────────────
        //  Counterpart Style Table — shows only the column for the user's style
        // ──────────────────────────────────────────────────────────────────────
        private static readonly string[] StyleOrder = ["Driver", "Expressive", "Amiable", "Analytical"];

        // counterpartData[yourStyle][counterpartStyle] = advice
        private static readonly Dictionary<string, Dictionary<string, string>> CounterpartData = new()
        {
            ["Driver"] = new()
            {
                ["Driver"]     = "Maintain peer status, share the responsibilities of leadership.",
                ["Expressive"] = "Shift your focus to a more general outlook, be less formal.",
                ["Amiable"]    = "Slow your pace and focus more on the relationships.",
                ["Analytical"] = "Focus on some detail in relation to the goals."
            },
            ["Expressive"] = new()
            {
                ["Driver"]     = "Shift focus more toward the goal, less generalities. Be a little less casual.",
                ["Expressive"] = "Listen more, take notes, don't try to out-talk each other.",
                ["Amiable"]    = "Slow your pace and focus more on the relationship.",
                ["Analytical"] = "Focus on some detail in relation to the goals."
            },
            ["Amiable"] = new()
            {
                ["Driver"]     = "Shift focus more toward the goal, less generalities.",
                ["Expressive"] = "Pick up the pace, focus less on the relationship.",
                ["Amiable"]    = "Focus more on the issues at hand and less on popularity and networking.",
                ["Analytical"] = "Focus less on the relationship and more on details."
            },
            ["Analytical"] = new()
            {
                ["Driver"]     = "Pick up the pace and focus less on details and more on the goal.",
                ["Expressive"] = "Focus a little less on detail. Be a little more casual.",
                ["Amiable"]    = "Focus a little more on the relationship. Be more casual.",
                ["Analytical"] = "Try to look at ideas more objectively. You both need to be right."
            }
        };

        private static readonly Dictionary<string, (string Hex, string Emoji, string Label)> StyleMeta = new()
        {
            ["Driver"]     = ("#E53935", "🔴", "Driver"),
            ["Expressive"] = ("#F39C12", "🟡", "Expressive"),
            ["Amiable"]    = ("#3498DB", "🔵", "Amiable"),
            ["Analytical"] = ("#27AE60", "🟢", "Analytical"),
        };

        private void BuildCounterpartTable(string userStyle)
        {
            CounterpartPanel.Children.Clear();

            var (userHex, userEmoji, _) = StyleMeta[userStyle];
            var userColor = (Color)ColorConverter.ConvertFromString(userHex);

            // ── Section title ──────────────────────────────────────────────
            var title = new TextBlock
            {
                Text = "🤝  Counterpart Style Guide",
                FontSize = 16, FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(0xF3, 0x9C, 0x12)),
                Margin = new Thickness(0, 0, 0, 4)
            };
            CounterpartPanel.Children.Add(title);

            var subtitle = new TextBlock
            {
                Text = $"You are {userEmoji} {userStyle} — here's how to adapt when working with each style",
                FontSize = 11,
                Foreground = (Brush)FindResource("ResultLabelText"),
                Margin = new Thickness(0, 0, 0, 12),
                TextWrapping = TextWrapping.Wrap
            };
            CounterpartPanel.Children.Add(subtitle);

            // ── Your-style badge ──────────────────────────────────────────
            var yourBadge = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(220, userColor.R, userColor.G, userColor.B)),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(20, 10, 20, 10),
                Margin = new Thickness(0, 0, 0, 14),
                HorizontalAlignment = HorizontalAlignment.Left
            };
            yourBadge.Effect = new DropShadowEffect { Color = userColor, BlurRadius = 12, Opacity = 0.5, ShadowDepth = 0 };
            yourBadge.Child = new TextBlock
            {
                Text = $"{userEmoji}  YOUR STYLE: {userStyle.ToUpper()}",
                FontSize = 14, FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Colors.White)
            };
            CounterpartPanel.Children.Add(yourBadge);

            // ── Column header row — one column per counterpart style ──────
            var headerGrid = new Grid { Margin = new Thickness(0, 0, 0, 0) };
            for (int i = 0; i < StyleOrder.Length; i++)
                headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            for (int i = 0; i < StyleOrder.Length; i++)
            {
                var s = StyleOrder[i];
                var (hex, emoji, label) = StyleMeta[s];
                var col = (Color)ColorConverter.ConvertFromString(hex);
                bool isSelf = s == userStyle;

                var hdrBorder = new Border
                {
                    Background   = new SolidColorBrush(Color.FromArgb(isSelf ? (byte)255 : (byte)210, col.R, col.G, col.B)),
                    CornerRadius = new CornerRadius(10, 10, 0, 0),
                    Padding      = new Thickness(10, 12, 10, 12),
                    Margin       = new Thickness(4, 0, 4, 0)
                };
                if (isSelf)
                    hdrBorder.Effect = new DropShadowEffect { Color = col, BlurRadius = 10, Opacity = 0.6, ShadowDepth = 0 };

                var hdrText = new TextBlock
                {
                    Text = $"{emoji}  {label}",
                    FontSize = 13, FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Colors.White),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    TextAlignment = TextAlignment.Center
                };

                if (isSelf)
                {
                    var star = new TextBlock
                    {
                        Text = "★ SAME STYLE",
                        FontSize = 9, FontWeight = FontWeights.Bold,
                        Foreground = new SolidColorBrush(Color.FromRgb(0xFF, 0xD7, 0x00)),
                        HorizontalAlignment = HorizontalAlignment.Center,
                        TextAlignment = TextAlignment.Center
                    };
                    var vsp = new StackPanel();
                    vsp.Children.Add(hdrText);
                    vsp.Children.Add(star);
                    hdrBorder.Child = vsp;
                }
                else
                {
                    hdrBorder.Child = hdrText;
                }

                Grid.SetColumn(hdrBorder, i);
                headerGrid.Children.Add(hdrBorder);
            }
            CounterpartPanel.Children.Add(headerGrid);

            // ── Single data row — user's style row, 4 counterpart columns ─
            var dataGrid = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            for (int i = 0; i < StyleOrder.Length; i++)
                dataGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            for (int c = 0; c < StyleOrder.Length; c++)
            {
                var counterStyle = StyleOrder[c];
                string advice = CounterpartData[userStyle][counterStyle];
                var (cHex, _, _) = StyleMeta[counterStyle];
                var cColor = (Color)ColorConverter.ConvertFromString(cHex);
                bool isSelf = counterStyle == userStyle;

                var cellBg = isSelf
                    ? new SolidColorBrush(Color.FromArgb(_isDarkMode ? (byte)70 : (byte)45, cColor.R, cColor.G, cColor.B))
                    : (_isDarkMode
                        ? new SolidColorBrush(Color.FromArgb(22, 255, 255, 255))
                        : new SolidColorBrush(Color.FromArgb(18, cColor.R, cColor.G, cColor.B)));

                var cell = new Border
                {
                    Background      = cellBg,
                    CornerRadius    = new CornerRadius(0, 0,
                                          c == StyleOrder.Length - 1 ? 8 : 4,
                                          c == 0 ? 8 : 4),
                    Margin          = new Thickness(4, 0, 4, 0),
                    Padding         = new Thickness(12, 14, 12, 14),
                    BorderBrush     = isSelf
                        ? new SolidColorBrush(Color.FromArgb(_isDarkMode ? (byte)140 : (byte)220,
                              cColor.R, cColor.G, cColor.B))
                        : new SolidColorBrush(_isDarkMode
                              ? Color.FromArgb(35, 255, 255, 255)
                              : Color.FromArgb(60, cColor.R, cColor.G, cColor.B)),
                    BorderThickness = new Thickness(isSelf ? 2 : 1)
                };
                if (isSelf)
                    cell.Effect = new DropShadowEffect { Color = cColor, BlurRadius = 10, Opacity = 0.35, ShadowDepth = 0 };

                // advice text: dark mode → bright near-white, light mode → near-black for maximum contrast
                var adviceFg = _isDarkMode
                    ? new SolidColorBrush(Color.FromRgb(0xEC, 0xF0, 0xF1))
                    : new SolidColorBrush(Color.FromRgb(0x17, 0x20, 0x2A));

                var adviceText = new TextBlock
                {
                    Text         = advice,
                    FontSize     = 12,
                    FontWeight   = isSelf ? FontWeights.SemiBold : FontWeights.Normal,
                    Foreground   = adviceFg,
                    TextWrapping = TextWrapping.Wrap,
                    LineHeight   = 19
                };
                cell.Child = adviceText;

                Grid.SetColumn(cell, c);
                dataGrid.Children.Add(cell);
            }
            CounterpartPanel.Children.Add(dataGrid);

            // ── Footer note ───────────────────────────────────────────────
            CounterpartPanel.Children.Add(new Separator
            {
                Margin     = new Thickness(0, 4, 0, 0),
                Background = (Brush)FindResource("SeparatorBrush")
            });
            CounterpartPanel.Children.Add(new TextBlock
            {
                Text       = $"★ Each column shows how you ({userStyle}) should adapt when working with that counterpart style",
                FontSize   = 10,
                FontStyle  = FontStyles.Italic,
                Foreground = (Brush)FindResource("ResultLabelText"),
                Margin     = new Thickness(0, 6, 0, 0),
                TextWrapping = TextWrapping.Wrap
            });
        }

        private void Retake_Click(object sender, RoutedEventArgs e)
        {
            foreach (var row in _assertRadios)
                foreach (var rb in row) rb.IsChecked = false;
            foreach (var row in _respRadios)
                foreach (var rb in row) rb.IsChecked = false;
            ShowPage(PageInstructions);
        }

        // ──────────────────────────────────────────────────────────────────────
        //  Scoring
        // ──────────────────────────────────────────────────────────────────────
        private static double ComputeScore(RadioButton[][] radios)
        {
            int sum = 0;
            foreach (var row in radios)
                for (int c = 0; c < row.Length; c++)
                    if (row[c].IsChecked == true) { sum += c + 1; break; }
            return sum / 15.0;
        }

        private static bool AllAnswered(RadioButton[][] radios)
        {
            foreach (var row in radios)
                if (!row.Any(rb => rb.IsChecked == true)) return false;
            return true;
        }

        private static string DetermineStyle(double assertScore, double respScore)
        {
            bool tells  = assertScore >= 2.5;
            bool people = respScore   >= 2.5;
            return (tells, people) switch
            {
                (false, false) => "Analytical",
                (true,  false) => "Driver",
                (false, true)  => "Amiable",
                (true,  true)  => "Expressive"
            };
        }

        private static string GetStyleDescription(string style) => style switch
        {
            "Analytical" =>
                "You are systematic, precise, and logical. You value accuracy and carefully " +
                "analyze information before making decisions. You prefer facts over feelings and " +
                "tend to be reserved but highly dependable.",
            "Driver" =>
                "You are decisive, results-driven, and direct. You take charge of situations, " +
                "thrive under pressure, and focus on achieving goals efficiently. You value " +
                "productivity and can sometimes appear blunt.",
            "Amiable" =>
                "You are warm, supportive, and relationship-oriented. You prioritize harmony and " +
                "cooperation, making you a great team player. You are empathetic and a good " +
                "listener who avoids conflict.",
            "Expressive" =>
                "You are enthusiastic, creative, and people-focused. You love to inspire others, " +
                "enjoy collaboration, and thrive in social settings. You are spontaneous, " +
                "persuasive, and big-picture oriented.",
            _ => ""
        };

        private static (string Emoji, string Tagline, string Specialist, string Want, string Focus, string Quote)
            GetStyleDetails(string style) => style switch
        {
            "Analytical" => (
                "🔬",
                "Task-Oriented · Asks",
                "Technical Specialist",
                "Accuracy",
                "How",
                "I trust in figures, data, facts, and my own knowledge. I believe in thought-out decisions and actions."),
            "Driver" => (
                "🚗",
                "Task-Oriented · Tells",
                "Control Specialist",
                "Results",
                "What",
                "I trust in myself and my skills. Results is what counts for me."),
            "Amiable" => (
                "🤝",
                "People-Oriented · Asks",
                "Support Specialist",
                "Security",
                "Why",
                "I lean towards the power of collaboration. I trust in the skills of others and the good in every person."),
            "Expressive" => (
                "🎨",
                "People-Oriented · Tells",
                "Social Specialist",
                "Applause",
                "Who",
                "I lean on the power of visions. I trust in my persuasive power."),
            _ => ("❓", "", "", "", "", "")
        };

        // ──────────────────────────────────────────────────────────────────────
        //  Chart drawing
        // ──────────────────────────────────────────────────────────────────────
        private void DrawChart(double assertScore, double respScore, bool isDark)
        {
            StyleChart.Children.Clear();
            double w = 420, h = 420;
            double cx = w / 2, cy = h / 2;
            double margin = 55;
            double axisLen = (w / 2) - margin;

            // Use higher opacity for quadrants in light mode so labels stay readable
            double quadOpacity = isDark ? 0.25 : 0.35;
            DrawQuadrantBg(StyleChart, margin, margin, cx - margin, cy - margin, "#1B5E20", quadOpacity);
            DrawQuadrantBg(StyleChart, cx, margin, w - margin - cx, cy - margin, "#B71C1C", quadOpacity);
            DrawQuadrantBg(StyleChart, margin, cy, cx - margin, h - margin - cy, "#0D47A1", quadOpacity);
            DrawQuadrantBg(StyleChart, cx, cy, w - margin - cx, h - margin - cy, "#E65100", quadOpacity);

            DrawLine(StyleChart, margin, cy, w - margin, cy, "#E74C3C", 2.5);
            DrawLine(StyleChart, cx, margin, cx, h - margin, "#3498DB", 2.5);

            // Tick/label color: white in dark mode, dark navy in light mode
            string tickColor = isDark ? "White" : "#1A1A2E";

            double[] ticks = [1.0, 1.5, 2.0, 2.5, 3.0, 3.5, 4.0];
            foreach (var t in ticks)
            {
                double xp = MapX(t, margin, axisLen, cx);
                DrawLine(StyleChart, xp, cy - 5, xp, cy + 5, tickColor, 1);
                AddText(StyleChart, t.ToString("0.#"), xp, cy + 8, 9, tickColor, HorizontalAlignment.Center);

                double yp = MapY(t, margin, axisLen, cy);
                DrawLine(StyleChart, cx - 5, yp, cx + 5, yp, tickColor, 1);
                AddText(StyleChart, t.ToString("0.#"), cx + 8, yp, 9, tickColor, HorizontalAlignment.Left);
            }

            AddText(StyleChart, "Asks",  margin - 4,     cy - 10, 11, "#E74C3C", HorizontalAlignment.Right, bold: true);
            AddText(StyleChart, "Tells", w - margin + 4, cy - 10, 11, "#E74C3C", HorizontalAlignment.Left,  bold: true);
            AddText(StyleChart, "Task-Oriented /\nHides Emotions",   cx, margin - 8,     10, "#3498DB", HorizontalAlignment.Center, multiline: true);
            AddText(StyleChart, "People-Oriented /\nShows Emotions", cx, h - margin + 4, 10, "#3498DB", HorizontalAlignment.Center, multiline: true);

            string anaColor = isDark ? "#4CAF50" : "#1B5E20";
            string drvColor = isDark ? "#EF5350" : "#B71C1C";
            string amiColor = isDark ? "#64B5F6" : "#0D47A1";
            string expColor = isDark ? "#FFB74D" : "#E65100";
            AddText(StyleChart, "Analytical", (margin + cx) / 2,         (margin + cy) / 2,     14, anaColor, HorizontalAlignment.Center, bold: true);
            AddText(StyleChart, "Driver",     (cx + w - margin) / 2,     (margin + cy) / 2,     14, drvColor, HorizontalAlignment.Center, bold: true);
            AddText(StyleChart, "Amiable",    (margin + cx) / 2,         (cy + h - margin) / 2, 14, amiColor, HorizontalAlignment.Center, bold: true);
            AddText(StyleChart, "Expressive", (cx + w - margin) / 2,     (cy + h - margin) / 2, 14, expColor, HorizontalAlignment.Center, bold: true);

            double xAssert = MapX(assertScore, margin, axisLen, cx);
            DrawX(StyleChart, xAssert, cy, "#E74C3C", 10);

            double yResp = MapY(respScore, margin, axisLen, cy);
            DrawX(StyleChart, cx, yResp, "#3498DB", 10);

            double xi = MapX(assertScore, margin, axisLen, cx);
            double yi = MapY(respScore, margin, axisLen, cy);
            // In light mode use a darker gold with black outline so smiley is visible
            string smileyColor = isDark ? "#FFD700" : "#B8860B";
            DrawSmiley(StyleChart, xi, yi, smileyColor, 14, isDark);
        }

        private static void DrawQuadrantBg(Canvas c, double x, double y, double w, double h, string hex, double opacity)
        {
            var rect = new Rectangle
            {
                Width = w, Height = h,
                Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)),
                Opacity = opacity, RadiusX = 4, RadiusY = 4
            };
            Canvas.SetLeft(rect, x); Canvas.SetTop(rect, y);
            c.Children.Add(rect);
        }

        private static void DrawLine(Canvas c, double x1, double y1, double x2, double y2, string hex, double thickness)
        {
            c.Children.Add(new Line
            {
                X1 = x1, Y1 = y1, X2 = x2, Y2 = y2,
                Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)),
                StrokeThickness = thickness
            });
        }

        private static void DrawX(Canvas c, double x, double y, string hex, double size)
        {
            var color = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            c.Children.Add(new Line { X1 = x-size, Y1 = y-size, X2 = x+size, Y2 = y+size, Stroke = color, StrokeThickness = 3, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round });
            c.Children.Add(new Line { X1 = x+size, Y1 = y-size, X2 = x-size, Y2 = y+size, Stroke = color, StrokeThickness = 3, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round });
        }

        private static void DrawSmiley(Canvas c, double x, double y, string hex, double r, bool isDark = true)
        {
            var color = (Color)ColorConverter.ConvertFromString(hex);
            // In light mode add a dark outline ellipse behind so the yellow pops
            if (!isDark)
            {
                var outline = new Ellipse
                {
                    Width = r * 2 + 4, Height = r * 2 + 4,
                    Stroke = new SolidColorBrush(Color.FromArgb(180, 60, 40, 0)),
                    StrokeThickness = 3,
                    Fill = new SolidColorBrush(Colors.Transparent)
                };
                Canvas.SetLeft(outline, x - r - 2); Canvas.SetTop(outline, y - r - 2);
                c.Children.Add(outline);
            }
            var face = new Ellipse
            {
                Width = r * 2, Height = r * 2,
                Stroke = new SolidColorBrush(color), StrokeThickness = 2,
                Fill = new SolidColorBrush(Color.FromArgb(isDark ? (byte)80 : (byte)200, color.R, color.G, color.B))
            };
            Canvas.SetLeft(face, x - r); Canvas.SetTop(face, y - r);
            c.Children.Add(face);
            var eyeColor = isDark ? color : Color.FromRgb(60, 40, 0);
            foreach (double ex in new[] { x - r * 0.35, x + r * 0.35 })
            {
                var eye = new Ellipse { Width = r * 0.25, Height = r * 0.25, Fill = new SolidColorBrush(eyeColor) };
                Canvas.SetLeft(eye, ex - r * 0.125); Canvas.SetTop(eye, y - r * 0.4);
                c.Children.Add(eye);
            }
            var smileColor = isDark ? color : Color.FromRgb(60, 40, 0);
            var smile = new Polyline { Stroke = new SolidColorBrush(smileColor), StrokeThickness = 2, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            for (int i = 0; i <= 10; i++)
            {
                double angle = Math.PI * i / 10.0;
                smile.Points.Add(new System.Windows.Point(x + Math.Cos(Math.PI + angle) * r * 0.5, y + r * 0.25 + Math.Sin(Math.PI + angle) * r * 0.3));
            }
            c.Children.Add(smile);
        }

        private static void AddText(Canvas c, string text, double x, double y, double fontSize,
            string hex, HorizontalAlignment ha, bool bold = false, bool multiline = false)
        {
            var tb = new TextBlock
            {
                Text = text, FontSize = fontSize,
                FontWeight = bold ? FontWeights.Bold : FontWeights.Normal,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)),
                TextAlignment = ha == HorizontalAlignment.Center ? TextAlignment.Center : TextAlignment.Left,
                TextWrapping = multiline ? TextWrapping.Wrap : TextWrapping.NoWrap
            };
            if (multiline) tb.MaxWidth = 100;
            tb.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            double tw = tb.DesiredSize.Width, th = tb.DesiredSize.Height;
            double ox = ha == HorizontalAlignment.Center ? -tw / 2 : ha == HorizontalAlignment.Right ? -tw : 0;
            Canvas.SetLeft(tb, x + ox); Canvas.SetTop(tb, y - th / 2);
            c.Children.Add(tb);
        }

        private static double MapX(double score, double margin, double axisLen, double cx)
            => margin + (score - 1.0) / 3.0 * (axisLen * 2);

        private static double MapY(double score, double margin, double axisLen, double cy)
            => margin + (score - 1.0) / 3.0 * (axisLen * 2);

        // ──────────────────────────────────────────────────────────────────────
        //  Export — Excel
        // ──────────────────────────────────────────────────────────────────────
        private void ExportExcel_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog
            {
                Title      = "Save Excel Report",
                Filter     = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName   = $"CommunicationStyle_{ResultStyleLabel.Text}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };
            if (dlg.ShowDialog() != true) return;

            using var wb = new XLWorkbook();

            // ── Sheet 1: Summary ────────────────────────────────────────────
            var ws = wb.Worksheets.Add("Summary");

            // Title
            ws.Cell(1, 1).Value = "Communication Styles Assessment — Results";
            ws.Range(1, 1, 1, 4).Merge().Style
                .Font.SetBold(true).Font.SetFontSize(16)
                .Fill.SetBackgroundColor(XLColor.FromHtml("#1A237E"))
                .Font.SetFontColor(XLColor.White)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            ws.Cell(2, 1).Value = $"Generated: {DateTime.Now:MMMM dd, yyyy  HH:mm}";
            ws.Range(2, 1, 2, 4).Merge().Style
                .Font.SetItalic(true).Font.SetFontColor(XLColor.Gray)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            ws.Row(1).Height = 28;
            ws.Row(2).Height = 18;

            // Score block
            int r = 4;
            void Header(int row, string text, string bgHex)
            {
                ws.Cell(row, 1).Value = text;
                ws.Range(row, 1, row, 4).Merge().Style
                    .Font.SetBold(true).Font.SetFontSize(12)
                    .Fill.SetBackgroundColor(XLColor.FromHtml(bgHex))
                    .Font.SetFontColor(XLColor.White)
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                ws.Row(row).Height = 22;
            }
            void DataRow(int row, string label, string value)
            {
                ws.Cell(row, 1).Value = label;
                ws.Cell(row, 2).Value = value;
                ws.Row(row).Height = 18;
                ws.Cell(row, 1).Style.Font.SetBold(true).Font.SetFontColor(XLColor.DarkSlateBlue);
                ws.Cell(row, 2).Style.Font.SetFontColor(XLColor.DarkBlue);
            }

            Header(r++, "📊  SCORES", "#283593");
            DataRow(r++, "Assertiveness Score",  AssertScoreLabel.Text);
            DataRow(r++, "Responsiveness Score", RespScoreLabel.Text);
            DataRow(r++, "Combined Score",       CombinedScoreLabel.Text);
            r++;

            Header(r++, "🎯  YOUR STYLE", "#1565C0");
            DataRow(r++, "Primary Style",  ResultStyleLabel.Text);
            DataRow(r++, "Tagline",         StyleTaglineLabel.Text);
            DataRow(r++, "Specialist Role", StyleSpecialistLabel.Text);
            DataRow(r++, "Core Want",       StyleWantLabel.Text);
            DataRow(r++, "Focus Question",  StyleFocusLabel.Text);
            r++;

            Header(r++, "💬  QUOTE", "#0D47A1");
            ws.Cell(r, 1).Value = StyleQuoteLabel.Text;
            ws.Range(r, 1, r, 4).Merge().Style
                .Font.SetItalic(true).Alignment.SetWrapText(true);
            ws.Row(r).Height = 36;
            r += 2;

            Header(r++, "💡  DESCRIPTION", "#0D47A1");
            ws.Cell(r, 1).Value = StyleDescLabel.Text;
            ws.Range(r, 1, r, 4).Merge().Style
                .Alignment.SetWrapText(true);
            ws.Row(r).Height = 52;
            r += 2;

            // ── Sheet 2: Counterpart Guide ──────────────────────────────────
            var ws2 = wb.Worksheets.Add("Counterpart Guide");
            ws2.Cell(1, 1).Value = $"Counterpart Style Guide — {ResultStyleLabel.Text}";
            ws2.Range(1, 1, 1, 5).Merge().Style
                .Font.SetBold(true).Font.SetFontSize(14)
                .Fill.SetBackgroundColor(XLColor.FromHtml("#F39C12"))
                .Font.SetFontColor(XLColor.White)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws2.Row(1).Height = 26;

            // Column headers
            ws2.Cell(2, 1).Value = "When YOU are " + ResultStyleLabel.Text + " and counterpart is...";
            ws2.Range(2, 1, 2, 1).Style.Font.SetBold(true).Font.SetItalic(true);

            string[] styleHexMap = ["#E53935", "#F39C12", "#3498DB", "#27AE60"];
            for (int ci = 0; ci < StyleOrder.Length; ci++)
            {
                ws2.Cell(3, ci + 1).Value = StyleOrder[ci];
                ws2.Cell(3, ci + 1).Style
                    .Font.SetBold(true).Font.SetFontColor(XLColor.White)
                    .Fill.SetBackgroundColor(XLColor.FromHtml(styleHexMap[ci]))
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws2.Column(ci + 1).Width = 34;
            }
            ws2.Row(3).Height = 22;

            string userStyle = ResultStyleLabel.Text;
            for (int ci = 0; ci < StyleOrder.Length; ci++)
            {
                string advice = CounterpartData[userStyle][StyleOrder[ci]];
                ws2.Cell(4, ci + 1).Value = advice;
                ws2.Cell(4, ci + 1).Style
                    .Alignment.SetWrapText(true)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Top);
                bool isSelf = StyleOrder[ci] == userStyle;
                if (isSelf)
                    ws2.Cell(4, ci + 1).Style.Fill.SetBackgroundColor(XLColor.FromHtml(styleHexMap[ci] + "44"));
            }
            ws2.Row(4).Height = 60;

            // ── Sheet 3: Raw Answers ─────────────────────────────────────────
            var ws3 = wb.Worksheets.Add("Raw Answers");
            ws3.Cell(1, 1).Value = "Assertiveness Answers";
            ws3.Range(1, 1, 1, 3).Merge().Style.Font.SetBold(true)
                .Fill.SetBackgroundColor(XLColor.FromHtml("#C0392B")).Font.SetFontColor(XLColor.White);
            ws3.Cell(1, 4).Value = "Responsiveness Answers";
            ws3.Range(1, 4, 1, 6).Merge().Style.Font.SetBold(true)
                .Fill.SetBackgroundColor(XLColor.FromHtml("#1A237E")).Font.SetFontColor(XLColor.White);
            ws3.Row(1).Height = 22;

            string[] aHdr = ["Row", "Left Label", "Right Label", "Row", "Left Label", "Right Label"];
            for (int h = 0; h < aHdr.Length; h++)
            {
                ws3.Cell(2, h + 1).Value = aHdr[h];
                ws3.Cell(2, h + 1).Style.Font.SetBold(true);
            }

            for (int i = 0; i < 15; i++)
            {
                int aVal = -1, rVal = -1;
                for (int c2 = 0; c2 < 4; c2++)
                {
                    if (_assertRadios[i][c2].IsChecked == true) aVal = c2 + 1;
                    if (_respRadios[i][c2].IsChecked   == true) rVal = c2 + 1;
                }
                int row3 = i + 3;
                ws3.Cell(row3, 1).Value = aVal > 0 ? aVal.ToString() : "—";
                ws3.Cell(row3, 2).Value = AssertRows[i].Left;
                ws3.Cell(row3, 3).Value = AssertRows[i].Right;
                ws3.Cell(row3, 4).Value = rVal > 0 ? rVal.ToString() : "—";
                ws3.Cell(row3, 5).Value = RespRows[i].Left;
                ws3.Cell(row3, 6).Value = RespRows[i].Right;
                ws3.Row(row3).Height = 16;
            }
            for (int col = 1; col <= 6; col++) ws3.Column(col).AdjustToContents();

            try
            {
                wb.SaveAs(dlg.FileName);
                ToastNotification.ShowSuccess("Excel report saved to:", dlg.FileName);
            }
            catch (Exception ex)
            {
                ToastNotification.ShowError("Excel export failed:", ex.Message);
            }
        }

        // ──────────────────────────────────────────────────────────────────────
        //  Export — PDF
        // ──────────────────────────────────────────────────────────────────────
        private void ExportPdf_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog
            {
                Title    = "Save PDF Report",
                Filter   = "PDF Document (*.pdf)|*.pdf",
                FileName = $"CommunicationStyle_{ResultStyleLabel.Text}_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
            };
            if (dlg.ShowDialog() != true) return;

            // Render chart canvas to a temp PNG so MigraDoc can embed it
            string chartPng = RenderChartToPng();

            var doc = new MdDoc.Document();
            doc.Info.Title   = "Communication Styles Assessment";
            doc.Info.Subject = $"Style: {ResultStyleLabel.Text}";

            // ── Styles ──────────────────────────────────────────────────────
            var bodyStyle = doc.Styles["Normal"];
            bodyStyle.Font.Name = "Segoe UI";
            bodyStyle.Font.Size = 10;

            var h1 = doc.Styles.AddStyle("H1", "Normal");
            h1.Font.Size = 20; h1.Font.Bold = true; h1.Font.Color = MdDoc.Colors.White;
            h1.ParagraphFormat.SpaceAfter = 4;

            var h2 = doc.Styles.AddStyle("H2", "Normal");
            h2.Font.Size = 13; h2.Font.Bold = true;
            h2.Font.Color = new MdColor(0x28, 0x35, 0x93);
            h2.ParagraphFormat.SpaceBefore = 10; h2.ParagraphFormat.SpaceAfter = 4;

            var lbl = doc.Styles.AddStyle("Lbl", "Normal");
            lbl.Font.Bold = true; lbl.Font.Color = new MdColor(0x1A, 0x1A, 0x2E);

            var italic = doc.Styles.AddStyle("Ital", "Normal");
            italic.Font.Italic = true;
            italic.Font.Color = new MdColor(0x44, 0x44, 0x44);

            // ── Page 1 ──────────────────────────────────────────────────────
            var sec = doc.AddSection();
            sec.PageSetup.PageFormat   = MdDoc.PageFormat.A4;
            sec.PageSetup.TopMargin    = "1.5cm";
            sec.PageSetup.BottomMargin = "1.5cm";
            sec.PageSetup.LeftMargin   = "2cm";
            sec.PageSetup.RightMargin  = "2cm";

            // Title banner
            var tbl = sec.AddTable();
            tbl.Borders.Width = 0;
            tbl.AddColumn("17cm");
            var titleRow = tbl.AddRow();
            titleRow.Shading.Color = new MdColor(0x1A, 0x23, 0x7E);
            titleRow.Cells[0].AddParagraph("Communication Styles Assessment \u2014 Results").Style = "H1";
            titleRow.Cells[0].Format.Alignment = MdDoc.ParagraphAlignment.Center;
            titleRow.Cells[0].VerticalAlignment = MdDoc.Tables.VerticalAlignment.Center;
            titleRow.Height = "1.2cm";

            sec.AddParagraph($"Generated: {DateTime.Now:MMMM dd, yyyy  HH:mm}").Style = "Ital";
            sec.AddParagraph();

            // Scores section
            var p = sec.AddParagraph("Scores"); p.Style = "H2";
            AddPdfRow(sec, "Assertiveness Score",  AssertScoreLabel.Text);
            AddPdfRow(sec, "Responsiveness Score", RespScoreLabel.Text);
            AddPdfRow(sec, "Combined Score",        CombinedScoreLabel.Text);

            sec.AddParagraph("Your Primary Style").Style = "H2";
            AddPdfRow(sec, "Style",           ResultStyleLabel.Text);
            AddPdfRow(sec, "Tagline",          StyleTaglineLabel.Text);
            AddPdfRow(sec, "Specialist Role",  StyleSpecialistLabel.Text);
            AddPdfRow(sec, "Core Want",         StyleWantLabel.Text);
            AddPdfRow(sec, "Focus Question",   StyleFocusLabel.Text);

            sec.AddParagraph("What I Say...").Style = "H2";
            sec.AddParagraph($"\"{StyleQuoteLabel.Text}\"").Style = "Ital";

            sec.AddParagraph("About You").Style = "H2";
            sec.AddParagraph(StyleDescLabel.Text);

            // Chart image
            sec.AddParagraph("Style Chart").Style = "H2";
            var img = sec.AddImage(chartPng);
            img.Width  = "10cm";
            img.Height = "10cm";
            img.LockAspectRatio = true;

            // ── Page 2: Counterpart Guide ───────────────────────────────────
            sec.AddPageBreak();
            sec.AddParagraph("Counterpart Style Guide").Style = "H2";
            sec.AddParagraph(
                $"You are {ResultStyleLabel.Text} \u2014 here's how to adapt when working with each style.");
            sec.AddParagraph();

            string userStyle2 = ResultStyleLabel.Text;
            string[] cpHex = ["#E53935", "#F39C12", "#3498DB", "#27AE60"];

            var cpTbl = sec.AddTable();
            cpTbl.Borders.Width = 0.5;
            cpTbl.Borders.Color = MdDoc.Colors.LightGray;
            for (int i = 0; i < StyleOrder.Length; i++)
                cpTbl.AddColumn("4.25cm");

            var hdrRow = cpTbl.AddRow();
            hdrRow.Height = "0.9cm";
            for (int i = 0; i < StyleOrder.Length; i++)
            {
                var wc = (Color)ColorConverter.ConvertFromString(cpHex[i]);
                hdrRow.Cells[i].Shading.Color = new MdColor(wc.R, wc.G, wc.B);
                var hp = hdrRow.Cells[i].AddParagraph(StyleOrder[i]);
                hp.Format.Font.Bold  = true;
                hp.Format.Font.Color = MdDoc.Colors.White;
                hp.Format.Alignment  = MdDoc.ParagraphAlignment.Center;
                hdrRow.Cells[i].VerticalAlignment = MdDoc.Tables.VerticalAlignment.Center;
            }

            var dataRow = cpTbl.AddRow();
            dataRow.TopPadding    = "0.2cm";
            dataRow.BottomPadding = "0.2cm";
            for (int i = 0; i < StyleOrder.Length; i++)
            {
                string advice = CounterpartData[userStyle2][StyleOrder[i]];
                dataRow.Cells[i].AddParagraph(advice);
                if (StyleOrder[i] == userStyle2)
                {
                    var wc = (Color)ColorConverter.ConvertFromString(cpHex[i]);
                    dataRow.Cells[i].Shading.Color =
                        new MdColor((byte)(wc.R | 0x60), (byte)(wc.G | 0x60), (byte)(wc.B | 0x60));
                }
            }

            // ── Page 3: Raw Answers ─────────────────────────────────────────
            sec.AddPageBreak();
            sec.AddParagraph("Raw Answer Log").Style = "H2";

            var ansTbl = sec.AddTable();
            ansTbl.Borders.Width = 0.3;
            ansTbl.Borders.Color = MdDoc.Colors.LightGray;
            ansTbl.AddColumn("1cm");
            ansTbl.AddColumn("4cm");
            ansTbl.AddColumn("4cm");
            ansTbl.AddColumn("1.5cm");
            ansTbl.AddColumn("1cm");
            ansTbl.AddColumn("4cm");
            ansTbl.AddColumn("4cm");

            var ansHdr = ansTbl.AddRow();
            ansHdr.Shading.Color = new MdColor(0xC0, 0x39, 0x2B);
            string[] ansHdrs = ["Scr", "Assertiveness \u2014 Left", "Right", "", "Scr", "Responsiveness \u2014 Left", "Right"];
            for (int h = 0; h < ansHdrs.Length; h++)
            {
                var hp2 = ansHdr.Cells[h].AddParagraph(ansHdrs[h]);
                hp2.Format.Font.Bold  = true;
                hp2.Format.Font.Color = MdDoc.Colors.White;
                hp2.Format.Font.Size  = 9;
            }

            for (int i = 0; i < 15; i++)
            {
                int aVal = -1, rVal = -1;
                for (int col = 0; col < 4; col++)
                {
                    if (_assertRadios[i][col].IsChecked == true) aVal = col + 1;
                    if (_respRadios[i][col].IsChecked   == true) rVal = col + 1;
                }
                var ar = ansTbl.AddRow();
                ar.Shading.Color = i % 2 == 0
                    ? new MdColor(0xF5, 0xF5, 0xF5)
                    : MdDoc.Colors.White;
                ar.Cells[0].AddParagraph(aVal > 0 ? aVal.ToString() : "\u2014").Format.Font.Bold = true;
                ar.Cells[1].AddParagraph(AssertRows[i].Left);
                ar.Cells[2].AddParagraph(AssertRows[i].Right);
                ar.Cells[3].AddParagraph("");
                ar.Cells[4].AddParagraph(rVal > 0 ? rVal.ToString() : "\u2014").Format.Font.Bold = true;
                ar.Cells[5].AddParagraph(RespRows[i].Left);
                ar.Cells[6].AddParagraph(RespRows[i].Right);
            }

            // ── Render ──────────────────────────────────────────────────────
            try
            {
                var renderer = new PdfDocumentRenderer { Document = doc };
                renderer.RenderDocument();
                renderer.PdfDocument.Save(dlg.FileName);
                ToastNotification.ShowSuccess("PDF report saved to:", dlg.FileName);
            }
            catch (Exception ex)
            {
                ToastNotification.ShowError("PDF export failed:", ex.Message);
            }
            finally
            {
                try { File.Delete(chartPng); } catch { /* temp file cleanup — best effort */ }
            }
        }

        private static void AddPdfRow(MdDoc.Section sec, string label, string value)
        {
            var p = sec.AddParagraph();
            var bold = p.AddFormattedText(label + ": ", MdDoc.TextFormat.Bold);
            bold.Font.Color = new MdColor(0x1A, 0x1A, 0x2E);
            p.AddText(value);
            p.Format.SpaceAfter = 2;
        }

        // ──────────────────────────────────────────────────────────────────────
        //  Render the StyleChart Canvas to a temp PNG file
        // ──────────────────────────────────────────────────────────────────────
        private string RenderChartToPng()
        {
            StyleChart.Measure(new System.Windows.Size(StyleChart.Width, StyleChart.Height));
            StyleChart.Arrange(new System.Windows.Rect(0, 0, StyleChart.Width, StyleChart.Height));

            var rtb = new RenderTargetBitmap(
                (int)StyleChart.Width, (int)StyleChart.Height, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(StyleChart);

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));

            string path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"CommStyleChart_{Guid.NewGuid():N}.png");
            using var fs = File.Create(path);
            encoder.Save(fs);
            return path;
        }
    }
}

