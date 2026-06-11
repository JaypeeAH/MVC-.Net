using AgentError.Models;
using AgentError.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AgentError.Views
{
    public partial class AddErrorView : UserControl
    {
        private readonly DatabaseService _db = new();

        public AddErrorView()
        {
            InitializeComponent();
            Loaded += AddErrorView_Loaded;
        }

        private void AddErrorView_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var user = SessionService.CurrentUser!;
                var agents = _db.GetAgentsBysupervisor(user.Id);
                CbAgent.ItemsSource = agents;

                var categories = _db.GetErrorCategories();
                CbCategory.ItemsSource = categories;

                DpDateReviewed.SelectedDate = DateTime.Today;
            }
            catch (Exception ex)
            {
                ShowStatus($"Failed to load form data: {ex.Message}", isError: true);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            TxtStatus.Visibility = Visibility.Collapsed;

            if (CbAgent.SelectedValue == null)
            {
                ShowStatus("Please select an agent.", isError: true); return;
            }
            if (CbCategory.SelectedValue == null)
            {
                ShowStatus("Please select an error category.", isError: true); return;
            }

            decimal? amount = null;
            if (!string.IsNullOrWhiteSpace(TxtTotalAmount.Text))
            {
                if (decimal.TryParse(TxtTotalAmount.Text, out var parsed))
                    amount = parsed;
                else
                {
                    ShowStatus("Total Amount must be a valid number.", isError: true); return;
                }
            }

            var user = SessionService.CurrentUser!;
            var record = new AgentErrorRecord
            {
                FkAgent = (int)CbAgent.SelectedValue,
                FkSupervisor = user.Id,
                FkCreatedBy = user.Id,
                FkDimErrorCategory = (int)CbCategory.SelectedValue,
                DateReviewed = DpDateReviewed.SelectedDate,
                DateTouchedByRep = DpDateTouched.SelectedDate,
                AccountNumber = NullIfEmpty(TxtAccountNumber.Text),
                OrderNumber = NullIfEmpty(TxtOrderNumber.Text),
                OrderType = (CbOrderType.SelectedItem as ComboBoxItem)?.Content?.ToString() is string ot && !string.IsNullOrEmpty(ot) ? ot : null,
                Supply = NullIfEmpty(TxtSupply.Text),
                IsContinueCare = ChkContinueCare.IsChecked,
                IsPossibleLoopback = ChkLoopback.IsChecked,
                IsRepCoached = ChkCoached.IsChecked,
                TotalAmount = amount,
                CorrectionAction = NullIfEmpty(TxtCorrectionAction.Text),
                Notes = NullIfEmpty(TxtNotes.Text)
            };

            try
            {
                _db.InsertAgentError(record);
                ShowStatus("?  Error logged successfully!", isError: false);
                ClearForm();
            }
            catch (Exception ex)
            {
                ShowStatus($"Failed to save: {ex.Message}", isError: true);
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e) => ClearForm();

        private void ClearForm()
        {
            CbAgent.SelectedIndex = -1;
            CbCategory.SelectedIndex = -1;
            DpDateReviewed.SelectedDate = DateTime.Today;
            DpDateTouched.SelectedDate = null;
            TxtAccountNumber.Clear();
            TxtOrderNumber.Clear();
            CbOrderType.SelectedIndex = 0;
            TxtSupply.Clear();
            TxtTotalAmount.Clear();
            TxtCorrectionAction.Clear();
            ChkContinueCare.IsChecked = false;
            ChkLoopback.IsChecked = false;
            ChkCoached.IsChecked = false;
            TxtNotes.Clear();
        }

        private void ShowStatus(string msg, bool isError)
        {
            TxtStatus.Text = msg;
            TxtStatus.Foreground = isError
                ? new SolidColorBrush(Color.FromRgb(248, 113, 113))
                : new SolidColorBrush(Color.FromRgb(52, 211, 153));
            TxtStatus.Visibility = Visibility.Visible;
        }

        private static string? NullIfEmpty(string? s) =>
            string.IsNullOrWhiteSpace(s) ? null : s.Trim();
    }
}
