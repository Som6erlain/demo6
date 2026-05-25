using demo6.Helpers;
using demo6.Interfaces;
using demo6.Models;
using demo6.Pages;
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

namespace demo6
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static User? User { get; set; }
        public IPagable CurrentPage { get; set; }
        public MainWindow(User? user)
        {
            User = user;
            CurrentPage = new ProductsPage();
            InitializeComponent();

            SetData();
        }

        private void SetData()
        {
            FrameContext.MainWindow = this;
            FrameContext.MainWindowFrame = MainFrame;
            FrameContext.SetPage(CurrentPage);

            if (User != null)
            {
                UserBlock.Text = User.UserData;
            }
            else
            {
                UserBlock.Text = "Гость";
            }
        }

        private void OnExit(object sender, RoutedEventArgs e)
        {
            User = null;
            new LoginWindow().Show();
            Close();
        }
    }
}