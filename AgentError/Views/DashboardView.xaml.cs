using AgentError.Services;
using LiveCharts;
using LiveCharts.Wpf;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AgentError.Views
{
    public partial class DashboardView : UserControl
    {
        private readonly DatabaseService _db = new();

        // Palette
        private static readonly SolidColorBrush[] Palette =
        {
            new(Color.FromRgb(96, 165, 250)),
            new(Color.FromRgb(52, 211, 153)),
            new(Color.FromRgb(251, 146, 60)),
            new(Color.FromRgb(248, 113, 113)),
            new(Color.FromRgb(167, 139, 250)),
            new(Color.FromRgb(251, 191, 36)),
            new(Color.FromRgb(34, 211, 238)),
            new(Color.FromRgb(232, 121, 249)),
        };

        public DashboardView()
        {
            InitializeComponent();
            Loaded += DashboardView_Loaded;
        }

        private void DashboardView_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var user = SessionService.CurrentUser;
                int? supId = SessionService.IsSupervisor ? user?.Id : user?.SupervisorId;

                LoadKpis(supId);
                LoadCategoryPie(supId);
                LoadSeverityBar(supId);
                LoadTrendLine(supId);
                LoadAgentBar(supId);
                BuildInsights(supId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dashboard error:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void LoadKpis(int? supId)
        {
            var (total, coached, amount) = _db.GetSummaryStats(supId);
            KpiTotal.Text = total.ToString("N0");
            KpiCoached.Text = coached.ToString("N0");
            KpiAmount.Text = amount.ToString("C0");
            KpiUncoached.Text = (total - coached).ToString("N0");
            KpiCoachedPct.Text = total > 0
                ? $"{coached * 100.0 / total:F1}% coaching rate"
                : "0% coaching rate";
        }

        private void LoadCategoryPie(int? supId)
        {
            var data = _db.GetErrorCountByCategory(supId);
            var series = new SeriesCollection();
            int i = 0;
            foreach (var kv in data.Take(8))
            {
                series.Add(new PieSeries
                {
                    Title = kv.Key,
                    Values = new ChartValues<double> { kv.Value },
                    Fill = Palette[i % Palette.Length],
                    Stroke = new SolidColorBrush(Color.FromRgb(15, 23, 42)),
                    StrokeThickness = 2,
                    DataLabels = false
                });
                i++;
            }
            PieCategory.Series = series;
        }

        private void LoadSeverityBar(int? supId)
        {
            var data = _db.GetErrorCountBySeverity(supId);
            var values = new ChartValues<double>(data.Values.Select(v => (double)v));
            var labels = data.Keys.ToArray();

            var series = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Errors",
                    Values = values,
                    Fill = Palette[0],
                    ColumnPadding = 6,
                    DataLabels = true,
                    Foreground = new SolidColorBrush(Color.FromRgb(203, 213, 225))
                }
            };
            BarSeverity.Series = series;
            BarSeverity.AxisX[0].Labels = labels;
        }

        private void LoadTrendLine(int? supId)
        {
            var data = _db.GetMonthlyErrorTrend(supId);
            var values = new ChartValues<double>(data.Values.Select(v => (double)v));
            var labels = data.Keys.ToArray();

            var series = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Errors",
                    Values = values,
                    Stroke = Palette[0],
                    Fill = new SolidColorBrush(Color.FromArgb(40, 96, 165, 250)),
                    PointGeometry = DefaultGeometries.Circle,
                    PointGeometrySize = 8,
                    PointForeground = Palette[0],
                    DataLabels = false
                }
            };
            LineTrend.Series = series;
            AxisTrendX.Labels = labels;
        }

        private void LoadAgentBar(int? supId)
        {
            var data = _db.GetErrorCountByAgent(supId);
            var top = data.OrderByDescending(kv => kv.Value).Take(8).ToList();
            var values = new ChartValues<double>(top.Select(kv => (double)kv.Value));
            var labels = top.Select(kv => kv.Key.Split(' ')[0]).ToArray();

            var series = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Errors",
                    Values = values,
                    Fill = Palette[2],
                    ColumnPadding = 6,
                    DataLabels = true,
                    Foreground = new SolidColorBrush(Color.FromRgb(203, 213, 225))
                }
            };
            BarAgents.Series = series;
            AxisAgentX.Labels = labels;
        }

        private void BuildInsights(int? supId)
        {
            var insights = new List<string>();
            var (total, coached, amount) = _db.GetSummaryStats(supId);

            if (total == 0)
            {
                insights.Add("? No errors recorded yet — great start!");
                InsightsList.ItemsSource = insights;
                return;
            }

            double coachRate = total > 0 ? coached * 100.0 / total : 0;
            if (coachRate < 50)
                insights.Add($"?? Coaching rate is low at {coachRate:F1}%. Consider scheduling coaching sessions for unaddressed errors.");
            else
                insights.Add($"? Good coaching rate of {coachRate:F1}%. Keep up the structured feedback!");

            var topCat = _db.GetErrorCountByCategory(supId).OrderByDescending(kv => kv.Value).FirstOrDefault();
            if (topCat.Key != null)
                insights.Add($"?? Most frequent error category: '{topCat.Key}' with {topCat.Value} occurrences. Consider targeted training on this area.");

            var topAgent = _db.GetErrorCountByAgent(supId).OrderByDescending(kv => kv.Value).FirstOrDefault();
            if (topAgent.Key != null)
                insights.Add($"?? {topAgent.Key} has the most errors ({topAgent.Value}). A 1-on-1 review session may be beneficial.");

            if (amount > 0)
                insights.Add($"?? Total financial impact from errors is {amount:C0}. Reducing repeat errors directly improves revenue.");

            var severity = _db.GetErrorCountBySeverity(supId);
            if (severity.TryGetValue("High", out int highCount) && highCount > 0)
                insights.Add($"?? {highCount} high-severity errors detected. These require immediate attention and corrective action.");

            var trend = _db.GetMonthlyErrorTrend(supId);
            if (trend.Count >= 2)
            {
                var last = trend.Values.TakeLast(2).ToList();
                if (last[1] > last[0])
                    insights.Add($"?? Error count increased this month ({last[1]} vs {last[0]} last month). Investigate root causes.");
                else if (last[1] < last[0])
                    insights.Add($"?? Error count decreased this month ({last[1]} vs {last[0]} last month). Positive progress!");
            }

            InsightsList.ItemsSource = insights;
        }
    }
}
