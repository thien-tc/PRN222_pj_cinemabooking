using Cinema.WPF.Services;
using Cinema.WPF.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Cinema.WPF.Views.StaffUserControls
{
    public partial class TodayShowtimeView : UserControl
    {
        private readonly TcpClientService _tcpService;

        public ObservableCollection<ShowtimeDto> Showtimes { get; set; } = new ObservableCollection<ShowtimeDto>();
        public ICommand RefreshCommand { get; }

        public TodayShowtimeView(TcpClientService tcpService)
        {
            InitializeComponent();
            _tcpService = tcpService;
            RefreshCommand = new RelayCommand(_ => LoadTodayShowtimes());
            DataContext = this;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadTodayShowtimes();
        }

        private async void LoadTodayShowtimes()
        {
            try
            {
                var responseStr = await _tcpService.SendCommandAsync("GET_TODAY_SHOWTIMES");
                var doc = JsonDocument.Parse(responseStr).RootElement;

                if (doc.GetProperty("Status").GetString() == "OK")
                {
                    Dispatcher.Invoke(() =>
                    {
                        Showtimes.Clear();
                        var dataArray = doc.GetProperty("Data");
                        foreach (var item in dataArray.EnumerateArray())
                        {
                            Showtimes.Add(new ShowtimeDto
                            {
                                ShowtimeId = item.GetProperty("ShowtimeId").GetInt32(),
                                MovieTitle = item.GetProperty("MovieTitle").GetString(),
                                RoomName = item.GetProperty("RoomName").GetString(),
                                StartTime = item.GetProperty("StartTime").GetDateTime(),
                                EndTime = item.GetProperty("EndTime").ValueKind != JsonValueKind.Null ? item.GetProperty("EndTime").GetDateTime() : null,
                                BasePrice = item.GetProperty("BasePrice").GetDecimal()
                            });
                        }
                        GridShowtimes.ItemsSource = Showtimes;
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách lịch chiếu: " + ex.Message);
            }
        }
    }

    public class ShowtimeDto
    {
        public int ShowtimeId { get; set; }
        public string MovieTitle { get; set; }
        public string RoomName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal BasePrice { get; set; }
    }
}
