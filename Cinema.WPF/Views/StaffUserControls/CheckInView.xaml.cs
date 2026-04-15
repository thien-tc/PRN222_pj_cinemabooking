using AForge.Video;
using AForge.Video.DirectShow;
using Cinema.WPF.Services;
using System;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using ZXing;
using ZXing.Windows.Compatibility;

#pragma warning disable CA1416 // Validate platform compatibility

namespace Cinema.WPF.Views.StaffUserControls
{
    public partial class CheckInView : UserControl
    {
        private FilterInfoCollection _filterInfoCollection;
        private VideoCaptureDevice _videoCaptureDevice;
        private readonly TcpClientService _tcpService;
        private bool _isScanning = true;   // Chặn việc quét liên tục 1 mã
        private ZXing.Windows.Compatibility.BarcodeReader _barcodeReader;

        public CheckInView()
        {
            InitializeComponent();
        }

        public CheckInView(TcpClientService tcpService) : this()
        {
            _tcpService = tcpService;
            LoadCameras();

            // Cấu hình Zxing reader
            _barcodeReader = new ZXing.Windows.Compatibility.BarcodeReader
            {
                AutoRotate = true,
                Options = new ZXing.Common.DecodingOptions { TryHarder = true }
            };

            // Ngừng camera khi chuyển View
            this.Unloaded += CheckInView_Unloaded;
        }

        private void LoadCameras()
        {
            _filterInfoCollection = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            foreach (FilterInfo filterInfo in _filterInfoCollection)
            {
                CameraList.Items.Add(filterInfo.Name);
            }
            if (CameraList.Items.Count > 0)
            {
                CameraList.SelectedIndex = 0;
            }
        }

        private void StartBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CameraList.SelectedIndex < 0) return;

            if (_videoCaptureDevice != null && _videoCaptureDevice.IsRunning)
            {
                _videoCaptureDevice.SignalToStop();
                _videoCaptureDevice = null;
            }

            _videoCaptureDevice = new VideoCaptureDevice(_filterInfoCollection[CameraList.SelectedIndex].MonikerString);
            _videoCaptureDevice.NewFrame += VideoCaptureDevice_NewFrame;
            _videoCaptureDevice.Start();
            
            _isScanning = true;
            ResultText.Text = "Đang quét...";
            ResultText.Foreground = System.Windows.Media.Brushes.Black;
        }

        private void StopBtn_Click(object sender, RoutedEventArgs e)
        {
            StopCamera();
        }

        private void VideoCaptureDevice_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            Bitmap bitmap = (Bitmap)eventArgs.Frame.Clone();

            // Hiển thị lên UI bằng Dispatcher
            Dispatcher.Invoke(() =>
            {
                CameraImage.Source = ConvertBitmapToImageSource(bitmap);
            });

            if (_isScanning)
            {
                var result = _barcodeReader.Decode(bitmap);
                if (result != null)
                {
                    _isScanning = false; // Tạm dừng quét
                    
                    // Xử lý Check In bằng TCP 
                    Dispatcher.Invoke(() =>
                    {
                        ProcessQrCodeAsync(result.Text);
                    });
                }
            }
            bitmap.Dispose();
        }

        private async void ProcessQrCodeAsync(string qrText)
        {
            try
            {
                ResultText.Text = "Đang xác thực mã vé...";
                ResultText.Foreground = System.Windows.Media.Brushes.Blue;

                string command = $"VERIFY_TICKET|{qrText}";
                string responseStr = await _tcpService.SendCommandAsync(command);
                
                var doc = JsonDocument.Parse(responseStr).RootElement;
                string status = doc.GetProperty("Status").GetString();
                string msg = doc.GetProperty("Message").GetString();

                if (status == "OK")
                {
                    ResultText.Text = msg; // Thành công! Phim: abc | ...
                    ResultText.Foreground = System.Windows.Media.Brushes.Green;
                }
                else
                {
                    ResultText.Text = msg;
                    ResultText.Foreground = System.Windows.Media.Brushes.Red;
                }
            }
            catch (Exception ex)
            {
                ResultText.Text = "Lỗi kết nối máy chủ!";
                ResultText.Foreground = System.Windows.Media.Brushes.Red;
            }

            // Đợi 3 giây rồi mở quét tiếp
            await Task.Delay(3000);
            _isScanning = true;
            ResultText.Text = "Đang quét...";
            ResultText.Foreground = System.Windows.Media.Brushes.Black;
        }

        private BitmapImage ConvertBitmapToImageSource(Bitmap bitmap)
        {
            using (MemoryStream memory = new MemoryStream())
            {
                bitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Bmp);
                memory.Position = 0;
                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = memory;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.EndInit();
                return bitmapImage;
            }
        }

        private void StopCamera()
        {
            if (_videoCaptureDevice != null && _videoCaptureDevice.IsRunning)
            {
                _videoCaptureDevice.SignalToStop();
                _videoCaptureDevice.WaitForStop();
                _videoCaptureDevice = null;
            }
        }

        private void CheckInView_Unloaded(object sender, RoutedEventArgs e)
        {
            StopCamera();
        }
    }
}
