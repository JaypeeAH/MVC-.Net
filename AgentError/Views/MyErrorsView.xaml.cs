using AgentError.Models;
using AgentError.Services;
using System.Windows;
using System.Windows.Controls;

namespace AgentError.Views
{
    public partial class MyErrorsView : UserControl
    {
        private readonly DatabaseService _db = new();
        private List<AgentErrorRecord> _allErrors = new();

        public MyErrorsView()
        {
            InitializeComponent();
            Loaded += MyErrorsView_Loaded;
        }

        private void MyErrorsView_Loaded(object sender, RoutedEventArgs e)
        {
            var user = SessionService.CurrentUser;
            if (user == null) return;

            if (SessionService.IsSupervisor)
            {
                TxtTitle.Text = "My Team's Errors";
                TxtSubTitle.Text = "All errors logged for agents under your supervision.";
            }
            else
            {
                TxtTitle.Text = "My Error Log";
                TxtSubTitle.Text = "Errors recorded for you by your supervisor.";
            }

            LoadData();
            PopulateFilters();
        }

        private void LoadData()
        {
            try
            {
                var user = SessionService.CurrentUser!;
                _allErrors = SessionService.IsSupervisor
                    ? _db.GetErrorsBySupervisor(user.Id)
                    : _db.GetErrorsByAgent(user.Id);
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load errors:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void PopulateFilters()
        {
            var agents = new List<object> { new { FullName = "All Agents", Id = -1 } };
            agents.AddRange(_allErrors.Select(e => new { FullName = e.AgentName, Id = e.FkAgent })
                                      .DistinctBy(a => a.Id)
                                      .OrderBy(a => a.FullName)
                                      .Cast<object>());
            CbFilterAgent.ItemsSource = agents;
            CbFilterAgent.DisplayMemberPath = "FullName";
            CbFilterAgent.SelectedValuePath = "Id";
            CbFilterAgent.SelectedIndex = 0;

            var severities = new List<string> { "All" };
            severities.AddRange(_allErrors.Select(e => e.ErrorSeverity).Distinct().OrderBy(s => s));
            CbFilterSeverity.ItemsSource = severities;
            CbFilterSeverity.SelectedIndex = 0;
        }

        private void ApplyFilters()
        {
            var filtered = _allErrors.AsEnumerable();

            if (CbFilterAgent.SelectedValue is int agentId && agentId != -1)
                filtered = filtered.Where(e => e.FkAgent == agentId);

            if (CbFilterSeverity.SelectedItem is string sev && sev != "All")
                filtered = filtered.Where(e => e.ErrorSeverity == sev);

            if (DpFrom.SelectedDate.HasValue)
                filtered = filtered.Where(e => e.CreatedAt.Date >= DpFrom.SelectedDate.Value.Date);

            if (DpTo.SelectedDate.HasValue)
                filtered = filtered.Where(e => e.CreatedAt.Date <= DpTo.SelectedDate.Value.Date);

            var result = filtered.ToList();
            DgErrors.ItemsSource = result;
            TxtCount.Text = $"Showing {result.Count} of {_allErrors.Count} records";
        }

        private void Filter_Changed(object sender, EventArgs e) => ApplyFilters();

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            CbFilterAgent.SelectedIndex = 0;
            CbFilterSeverity.SelectedIndex = 0;
            DpFrom.SelectedDate = null;
            DpTo.SelectedDate = null;
            ApplyFilters();
        }
    }
}
