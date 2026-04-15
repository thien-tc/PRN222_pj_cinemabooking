using Cinema.WPF.Services;
using System;
using System.Text.Json;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Cinema.WPF.Views.StaffUserControls
{
    public partial class QRCodeWindow : Window
    {
        private readonly TcpClientService _tcpService;
        private readonly int _bookingId;
        private readonly string _qrUrl;
        private readonly decimal _totalAmount;

        public QRCodeWindow(TcpClientService tcpService, int bookingId, string qrUrl, decimal totalAmount)
        {
            InitializeComponent();
            _tcpService = tcpService;
            _bookingId = bookingId;
            _qrUrl = qrUrl;
            _totalAmount = totalAmount;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            TxtAmount.Text = $"Số tiền: {_totalAmount:N0} VNĐ";
            try
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(_qrUrl, UriKind.Absolute);
                bitmap.EndInit();
                ImgQR.Source = bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải mã QR: " + ex.Message);
            }
        }

        private async void BtnConfirm_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Gọi command lên Server để Confirm
                string command = $"CONFIRM_OFFLINE_BOOKING|{_bookingId}";
                var response = await _tcpService.SendCommandAsync(command);
                var doc = JsonDocument.Parse(response).RootElement;
                if(doc.GetProperty("Status").GetString() == "OK")
                {
                    MessageBox.Show("Đã xác nhận thanh toán và in vé thành công!", "Hoàn Tất", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true; // Báo về cho PosView là Success
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Lỗi: " + doc.GetProperty("Message").GetString(), "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi máy chủ: " + ex.Message);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            // Trả result false, Staff có thể chọn payment lại hoặc báo KH huỷ
            DialogResult = false;
            this.Close();
        }
    }
}
