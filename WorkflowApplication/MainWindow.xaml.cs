using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Extensions.DependencyInjection;
using WorkflowApplication.ViewModels;
using WorkflowApplication.Models;

namespace WorkflowApplication
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
            // DataContext is set by App.xaml.cs
            // Wire up events after window is loaded
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Wire up the DataGrid double-click event
            if (FindName("UnassignedCasesGrid") is DataGrid grid && DataContext is MainViewModel vm)
            {
                grid.MouseDoubleClick += (s, args) =>
                {
                    if (grid.SelectedItem is Case caseItem)
                    {
                        vm.OpenCaseCommand.Execute(caseItem);
                    }
                };
            }
        }
    }
}
