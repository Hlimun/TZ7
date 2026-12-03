using System.Windows;
using TZ7.ViewModels;

namespace TZ7
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var vm = new MainViewModel();
            DataContext = vm;
            Closing += (_, _) => vm.Save();
        }
    }
}