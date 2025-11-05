using System.Globalization;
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

namespace MiniDashboard.App
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // --- Code-Behind for Search Key Event (Minimal Logic) ---
        private void SearchQuery_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                // Trigger the search command on Enter key press
                var viewModel = DataContext as ViewModels.MainViewModel;
                if (viewModel != null && viewModel.SearchItemsCommand.CanExecute(null))
                {
                    viewModel.SearchItemsCommand.Execute(null);
                }
            }
        }
    }

    // --- CONVERTERS (Only keeping the one not moved to the Converters folder) ---

    // FIX: Must be declared public for XAML to instantiate it
    public class BooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is bool b && b) ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}