using System.Windows;
using EDMDataModelApp.ViewModels;
namespace EDMDataModelApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
