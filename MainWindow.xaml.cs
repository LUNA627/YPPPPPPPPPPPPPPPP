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

namespace prack6_TRPO
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainWindowClass _mainClass = new MainWindowClass();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = _mainClass;
        }

        private void PassBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainWindowClass mainClass) 
            {
                mainClass.RegistrationForm.Password = ((PasswordBox)sender).Password;
            }
        }

        private void RegPassBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
        
            if (DataContext is MainWindowClass mainClass)
            {
                mainClass.RegistrationForm.RepeatPassword = ((PasswordBox)sender).Password;
            }

            
        }

        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            _mainClass.SaveDataRegistrationForm();
            MessageBox.Show(_mainClass.Massage);
        }


        private void LoginPassBox_PasswordChanged(object sender, RoutedEventArgs e)
        {

            if (DataContext is MainWindowClass mainClass)
            {
                mainClass.LoginForm.Password = ((PasswordBox)sender).Password;

            }


        }

        private void ButtonEnter_Click(object sender, RoutedEventArgs e)
        {
            _mainClass.EnterLoginForm();
            MessageBox.Show(_mainClass.Massage);
        }

        private void TestButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainWindowClass vm)
            {
                vm.TestData();
            }
        }
    }
}