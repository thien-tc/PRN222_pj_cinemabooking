using Cinema.WPF.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Cinema.WPF.Views.StaffUserControls
{
    public partial class PosView : UserControl
    {
        private readonly TcpClientService _tcpService;
        private int _selectedShowtimeId = 0;
        private List<SeatDto> _currentSeats = new List<SeatDto>();
        private List<int> _selectedSeatIds = new List<int>();

        public PosView(TcpClientService tcpService)
        {
            InitializeComponent();
            _tcpService = tcpService;
        }

        private async void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadShowtimesAsync();
        }

        private async Task LoadShowtimesAsync()
        {
            try
            {
                var responseStr = await _tcpService.SendCommandAsync("GET_TODAY_SHOWTIMES");
                var doc = JsonDocument.Parse(responseStr).RootElement;
                if (doc.GetProperty("Status").GetString() == "OK")
                {
                    var dataArray = doc.GetProperty("Data");
                    var list = new List<ShowtimeDisplay>();
                    foreach (var item in dataArray.EnumerateArray())
                    {
                        list.Add(new ShowtimeDisplay
                        {
                            ShowtimeId = item.GetProperty("ShowtimeId").GetInt32(),
                            MovieTitle = item.GetProperty("MovieTitle").GetString(),
                            RoomName = item.GetProperty("RoomName").GetString(),
                            StartTime = item.GetProperty("StartTime").GetDateTime()
                        });
                    }
                    CbShowtimes.ItemsSource = list;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách lịch chiếu: " + ex.Message);
            }
        }

        private async void CbShowtimes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CbShowtimes.SelectedItem is ShowtimeDisplay st)
            {
                _selectedShowtimeId = st.ShowtimeId;
                _selectedSeatIds.Clear();
                UpdateSelectedSeatsText();
                await LoadSeatMapAsync(_selectedShowtimeId);
            }
        }

        private async Task LoadSeatMapAsync(int showtimeId)
        {
            SeatWrapPanel.Children.Clear();
            _currentSeats.Clear();
            try
            {
                string command = $"GET_SHOWTIME_SEATS|{showtimeId}";
                var responseStr = await _tcpService.SendCommandAsync(command);
                var doc = JsonDocument.Parse(responseStr).RootElement;
                if (doc.GetProperty("Status").GetString() == "OK")
                {
                    var dataArray = doc.GetProperty("Data");
                    foreach (var item in dataArray.EnumerateArray())
                    {
                        var seat = new SeatDto
                        {
                            SeatId = item.GetProperty("SeatId").GetInt32(),
                            SeatRow = item.GetProperty("SeatRow").GetString(),
                            SeatNumber = item.GetProperty("SeatNumber").GetInt32(),
                            SeatType = item.GetProperty("SeatType").GetInt32(),
                            IsAvailable = item.GetProperty("IsAvailable").GetBoolean()
                        };
                        _currentSeats.Add(seat);

                        // Create UI Button
                        Button btn = new Button
                        {
                            Content = $"{seat.SeatRow}{seat.SeatNumber}",
                            Width = 40,
                            Height = 40,
                            Margin = new Thickness(5),
                            Tag = seat,
                            FontWeight = FontWeights.Bold,
                            Foreground = Brushes.White,
                            BorderThickness = new Thickness(0)
                        };
                        
                        btn.Background = seat.IsAvailable ? (SolidColorBrush)(new BrushConverter().ConvertFrom("#2ECC71")) : (SolidColorBrush)(new BrushConverter().ConvertFrom("#E74C3C"));
                        if (!seat.IsAvailable)
                        {
                            btn.IsEnabled = false;
                        }
                        else
                        {
                            btn.Click += SeatBtn_Click;
                        }

                        SeatWrapPanel.Children.Add(btn);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị sơ đồ ghế: " + ex.Message);
            }
        }

        private void SeatBtn_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn?.Tag is SeatDto seat)
            {
                if (_selectedSeatIds.Contains(seat.SeatId))
                {
                    // Xóa chọn
                    _selectedSeatIds.Remove(seat.SeatId);
                    btn.Background = (SolidColorBrush)(new BrushConverter().ConvertFrom("#2ECC71"));
                }
                else
                {
                    // Chọn
                    _selectedSeatIds.Add(seat.SeatId);
                    btn.Background = (SolidColorBrush)(new BrushConverter().ConvertFrom("#F1C40F")); // Vàng đang chọn
                }
                UpdateSelectedSeatsText();
            }
        }

        private void UpdateSelectedSeatsText()
        {
            var selectedNames = _currentSeats.Where(s => _selectedSeatIds.Contains(s.SeatId)).Select(s => $"{s.SeatRow}{s.SeatNumber}");
            TxtSelectedSeats.Text = _selectedSeatIds.Count > 0 ? string.Join(", ", selectedNames) : "Chưa chọn ghế nào.";
        }

        private async void PayBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedShowtimeId == 0 || _selectedSeatIds.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn suất chiếu và vé trước khi thanh toán.");
                return;
            }

            string paymentType = "Cash";
            if (CbPaymentMethod.SelectedIndex == 1) paymentType = "Transfer";

            var payload = new
            {
                StaffId = 1, // Fix tạm thành 1. Thực tế cần lấy từ Login Session
                ShowtimeId = _selectedShowtimeId,
                SeatIds = _selectedSeatIds,
                PaymentMethod = paymentType
            };

            string json = JsonSerializer.Serialize(payload);
            string command = $"CREATE_OFFLINE_BOOKING|{json}";

            try
            {
                var response = await _tcpService.SendCommandAsync(command);
                var doc = JsonDocument.Parse(response).RootElement;
                string status = doc.GetProperty("Status").GetString();
                
                if(status == "OK")
                {
                    MessageBox.Show("Thanh toán tiền mặt và xuất vé thành công!", "Hoàn Tất", MessageBoxButton.OK, MessageBoxImage.Information);
                    // Reload map
                    _selectedSeatIds.Clear();
                    UpdateSelectedSeatsText();
                    await LoadSeatMapAsync(_selectedShowtimeId);
                }
                else if (status == "OK_QR")
                {
                    int bookingId = doc.GetProperty("BookingId").GetInt32();
                    string qrUrl = doc.GetProperty("QrUrl").GetString();
                    decimal totalAmount = doc.GetProperty("TotalAmount").GetDecimal();
                    
                    // Show QR Code Window
                    var qrWindow = new QRCodeWindow(_tcpService, bookingId, qrUrl, totalAmount);
                    bool? result = qrWindow.ShowDialog();
                    
                    if(result == true)
                    {
                         // Xác nhận thành công từ nhân viên
                         _selectedSeatIds.Clear();
                         UpdateSelectedSeatsText();
                         await LoadSeatMapAsync(_selectedShowtimeId);
                    }
                    else
                    {
                         // Nhân viên huỷ (đã đóng popup, không thanh toán popup)
                         MessageBox.Show("Đã huỷ thanh toán chuyển khoản.", "Huỷ", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Lỗi thanh toán: " + doc.GetProperty("Message").GetString(), "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi máy chủ: " + ex.Message);
            }
        }
    }

    public class ShowtimeDisplay
    {
        public int ShowtimeId { get; set; }
        public string MovieTitle { get; set; }
        public string RoomName { get; set; }
        public DateTime StartTime { get; set; }
        public string DisplayName => $"{StartTime:HH:mm} | {MovieTitle} - {RoomName}";
    }

    public class SeatDto
    {
        public int SeatId { get; set; }
        public string SeatRow { get; set; }
        public int SeatNumber { get; set; }
        public int SeatType { get; set; }
        public bool IsAvailable { get; set; }
    }
}
