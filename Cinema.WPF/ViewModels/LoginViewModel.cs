using Cinema.WPF.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Cinema.WPF.ViewModels
{
    public class LoginViewModel: ObservableObject
    {
        private readonly TcpClientService _tcpService;
        private string _email;
        public string Email { get => _email; set { _email = value; OnPropertyChanged(); } }
        private string _errorMessage;

        public string ErrorMessage { get => _errorMessage; set { _errorMessage = value; OnPropertyChanged(); } }

        public ICommand LoginCommand { get; }

        public LoginViewModel()
        {
            _tcpService = new TcpClientService();

            LoginCommand = new RelayCommand(async (param) => await ExecutionLogin(param as PasswordBox));
        }

        private async Task ExecutionLogin(PasswordBox passwordBox)
        {
            if(string.IsNullOrWhiteSpace(Email) || passwordBox == null || string.IsNullOrWhiteSpace(passwordBox.Password))
            {
                ErrorMessage = "Vui long đăng nhập đầy đủ email và mật khẩu!";
                return;
            }

            ErrorMessage = "Đang kết nối Server ...";

            bool isConnected = await _tcpService.ConnectAsync("127.0.0.1", 8888);
            if (!isConnected)
            {
                ErrorMessage = "không thể kết nối đến máy chủ";
                return;
            }

            string command = $"LOGIN|{Email}|{passwordBox.Password}";
            string responseJson = await _tcpService.SendCommandAsync(command);
            try
            {
                var doc = JsonDocument.Parse(responseJson).RootElement;
                string status = doc.GetProperty("Status").GetString();

                if(status  == "OK")
                {
                    string role = doc.GetProperty("Role").GetString();
                    string fullName = doc.GetProperty("FullName").GetString();
                    MessageBox.Show($"Chào mừng {fullName}!\nVai trò: {role}", "Thành công");

                    if (role == "Admin" || role == "Manager")
                    {
                        // Mở Management Window
                        // var adminWindow = new AdminWindow();
                        // adminWindow.Show();
                    }
                    else if (role == "Staff")
                    {
                        // Mở Staff Scanner Window
                        var staffWindow = new Views.StaffWindow(_tcpService, fullName);
                        staffWindow.Show();
                    }
                    // Đóng cửa sổ Login hiện tại
                    Application.Current.MainWindow.Close();
                }
                else
                {
                    ErrorMessage = doc.GetProperty("Message").GetString();
                    _tcpService.Disconnect();
                }

            }
            catch
            {
                ErrorMessage = "Lỗi không thể đọc phản hồi từ máy chủ.";
                _tcpService.Disconnect();
            }

        }

    }
}
