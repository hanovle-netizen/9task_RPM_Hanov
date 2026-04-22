using System.Windows;
using PhoneBook.ViewModels;

namespace PhoneBook
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // MVVM: DataContext связывает View с ViewModel — все привязки {Binding ...} разрешаются через него
            DataContext = new MainViewModel();
        }
    }
}
