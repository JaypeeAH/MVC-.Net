using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CompassWpf.Models;

namespace CompassWpf.Views
{
    public partial class SupervisorDialog : Window
    {
        public LSW_Supervisor Supervisor { get; private set; }

        public SupervisorDialog(LSW_Supervisor? existingSupervisor = null)
        {
            InitializeComponent();

            if (existingSupervisor != null)
            {
                Supervisor = existingSupervisor;
                EmailTextBox.Text = existingSupervisor.Title;
                NameTextBox.Text = existingSupervisor.LSW_SupervisorName;
                
                // Set Role
                if (!string.IsNullOrWhiteSpace(existingSupervisor.LSW_Role))
                {
                    var roleItem = RoleComboBox.Items.OfType<ComboBoxItem>()
                        .FirstOrDefault(item => item.Content.ToString() == existingSupervisor.LSW_Role);
                    if (roleItem != null)
                    {
                        RoleComboBox.SelectedItem = roleItem;
                    }
                }
                
                DepartmentTextBox.Text = existingSupervisor.LSW_Department;
                
                // Set Position - either select from list or set as custom text
                if (!string.IsNullOrWhiteSpace(existingSupervisor.LSW_Position))
                {
                    var positionItem = PositionComboBox.Items.OfType<ComboBoxItem>()
                        .FirstOrDefault(item => item.Content.ToString() == existingSupervisor.LSW_Position);
                    if (positionItem != null)
                    {
                        PositionComboBox.SelectedItem = positionItem;
                    }
                    else
                    {
                        PositionComboBox.Text = existingSupervisor.LSW_Position;
                    }
                }
                
                ManagerEmailTextBox.Text = existingSupervisor.LSW_ManagerEmail;
                DirectorEmailTextBox.Text = existingSupervisor.LSW_DirectorEmail;
                
                var isActive = existingSupervisor.LSW_IsActive?.ToLower();
                IsActiveComboBox.SelectedIndex = isActive == "yes" ? 0 : 
                                                 isActive == "no" ? 1 : 
                                                 isActive == "active" ? 2 : 3;
                
                HeaderText.Text = "Edit Supervisor";
            }
            else
            {
                Supervisor = new LSW_Supervisor();
                IsActiveComboBox.SelectedIndex = 0;
                RoleComboBox.SelectedIndex = 0; // Default to User
                HeaderText.Text = "Add Supervisor";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("Email is required.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Name is required.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Supervisor.Title = EmailTextBox.Text;
            Supervisor.LSW_SupervisorName = NameTextBox.Text;
            
            // Get Role from ComboBox
            Supervisor.LSW_Role = RoleComboBox.SelectedItem != null 
                ? ((ComboBoxItem)RoleComboBox.SelectedItem).Content.ToString() 
                : "User";
            
            Supervisor.LSW_Department = DepartmentTextBox.Text;
            
            // Get Position from ComboBox (can be selected item or custom text)
            Supervisor.LSW_Position = PositionComboBox.Text;
            
            Supervisor.LSW_ManagerEmail = ManagerEmailTextBox.Text;
            Supervisor.LSW_DirectorEmail = DirectorEmailTextBox.Text;
            Supervisor.LSW_IsActive = IsActiveComboBox.SelectedItem != null 
                ? ((ComboBoxItem)IsActiveComboBox.SelectedItem).Content.ToString() 
                : "Yes";

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
