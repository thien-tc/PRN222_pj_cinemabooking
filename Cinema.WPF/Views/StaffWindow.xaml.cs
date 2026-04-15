using Cinema.WPF.Services;
using Cinema.WPF.ViewModels;
using System.Windows;

namespace Cinema.WPF.Views
{
    public partial class StaffWindow : Window
    {
        public StaffWindow(TcpClientService tcpService, string fullName)
        {
            InitializeComponent();
            DataContext = new StaffViewModel(this, tcpService, fullName);
        }
    }
}
