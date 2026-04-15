using Cinema.WPF.Services;
using Cinema.WPF.Views.StaffUserControls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Cinema.WPF.ViewModels
{
    public class StaffViewModel : ObservableObject
    {
        private readonly TcpClientService _tcpService;
        private readonly Window _currentWindow;

        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        private string _staffName;
        public string StaffName
        {
            get => _staffName;
            set { _staffName = value; OnPropertyChanged(); }
        }

        public ICommand ChangeViewCommand { get; }
        public ICommand LogoutCommand { get; }

        public StaffViewModel(Window window, TcpClientService tcpService, string staffName)
        {
            _currentWindow = window;
            _tcpService = tcpService;
            StaffName = staffName;

            ChangeViewCommand = new RelayCommand(ChangeView);
            LogoutCommand = new RelayCommand(Logout);

            // Default View
            ChangeView("CheckIn");
        }

        private void ChangeView(object parameter)
        {
            string viewName = parameter as string;
            switch (viewName)
            {
                case "CheckIn":
                    CurrentView = new CheckInView(_tcpService);
                    break;

                case "POS":
                    CurrentView = new PosView(_tcpService);
                    break;

                case "TodayShowtimes":
                    CurrentView = new TodayShowtimeView(_tcpService);
                    break;
            }
        }

        private void Logout(object obj)
        {
            var result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Đăng Xuất", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                _tcpService.Disconnect();
                var loginWindow = new Views.LoginWindow();
                loginWindow.Show();
                _currentWindow.Close();
            }
        }
    }
}
