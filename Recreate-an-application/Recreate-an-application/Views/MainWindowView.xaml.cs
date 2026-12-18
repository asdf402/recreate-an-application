using Recreate_an_application.ViewModels;
using System.Windows;

namespace Recreate_an_application
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MainWindowViewModel(new Repository.PersonRepository());
        }
    }
}