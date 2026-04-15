using Cinema.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace Cinema.TcpServer.Handlers
{
    public class BookingHandler
    {
        private readonly IBookingService _bookingService;
        private readonly IVietQRService _vietQrService;

        public BookingHandler(IBookingService bookingService, IVietQRService vietQrService)
        {
            _bookingService = bookingService;
            _vietQrService = vietQrService;
        }

        public async Task<string> HandleCreateOfflineBookingAsync(string jsonPayload)
        {
            try
            {
                var request = JsonSerializer.Deserialize<OfflineBookingRequest>(jsonPayload);

                if (request == null || request.ShowtimeId <= 0 || request.SeatIds == null || request.SeatIds.Count == 0)
                {
                    return JsonSerializer.Serialize(new { Status = "ERROR", Message = "Dữ liệu đặt vé không hợp lệ." });
                }

                bool isTransfer = request.PaymentMethod == "Transfer";

                var booking = await _bookingService.CreateOfflineBookingAsync(
                    request.StaffId,
                    request.ShowtimeId,
                    request.SeatIds,
                    isTransfer ? "Transfer" : "Cash",
                    isPending: isTransfer
                );

                if (isTransfer)
                {
                    string qrUrl = _vietQrService.GenerateQRUrlAsync(booking.BookingId, booking.TotalPrice ?? 0);
                    return JsonSerializer.Serialize(new 
                    { 
                        Status = "OK_QR", 
                        Message = "Vui lòng cho khách quét mã thanh toán.", 
                        BookingId = booking.BookingId,
                        QrUrl = qrUrl,
                        TotalAmount = booking.TotalPrice
                    });
                }

                return JsonSerializer.Serialize(new 
                { 
                    Status = "OK", 
                    Message = "Thanh toán thành công!", 
                    BookingId = booking.BookingId 
                });
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new { Status = "ERROR", Message = "Lỗi tạo vé tại quầy: " + ex.Message });
            }
        }

        public async Task<string> HandleConfirmOfflineBookingAsync(string bookingIdStr)
        {
            try
            {
                if (int.TryParse(bookingIdStr, out int bookingId))
                {
                    await _bookingService.ConfirmOfflineBookingAsync(bookingId, "Transfer");
                    return JsonSerializer.Serialize(new { Status = "OK", Message = "Xác nhận chuyển khoản thành công!" });
                }
                return JsonSerializer.Serialize(new { Status = "ERROR", Message = "Booking ID không hợp lệ." });
            }
            catch(Exception ex)
            {
                 return JsonSerializer.Serialize(new { Status = "ERROR", Message = "Lỗi xác nhận chuyển khoản: " + ex.Message });
            }
        }
    }

    public class OfflineBookingRequest
    {
        public int StaffId { get; set; }
        public int ShowtimeId { get; set; }
        public List<int> SeatIds { get; set; } = new List<int>();
        public string PaymentMethod { get; set; } = "Cash";
    }
}
