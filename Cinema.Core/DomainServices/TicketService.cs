using Cinema.Core.Entities;
using Cinema.Core.Enums;
using Cinema.Core.Interfaces.Repositories;
using Cinema.Core.Interfaces.Services;
using System.Linq;
using System.Threading.Tasks;

namespace Cinema.Core.DomainServices
{
    public class TicketService : ITicketService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IQRCodeService _qrCodeService;

        public TicketService(IUnitOfWork unitOfWork, IQRCodeService qrCodeService)
        {
            _unitOfWork = unitOfWork;
            _qrCodeService = qrCodeService;
        }

        public async Task<(bool IsSuccess, string Message)> VerifyAndCheckInTicketAsync(string qrText)
        {
            // Bước 1: Gọi hàm ValidateTicketCode có sẵn tại tầng Infrastructure (thông qua IQRCodeService)
            if (!_qrCodeService.ValidateTicketCode(qrText, out int bookingId))
            {
                return (false, "Mã QR không hợp lệ hoặc đã bị chỉnh sửa.");
            }

            // Bước 2: Lấy Booking kèm BookingSeats
            var booking = await _unitOfWork.BookingRepository.GetBookingWithDetailAsync(bookingId);
            
            if (booking == null)
            {
                return (false, "Không tìm thấy thông tin vé trong hệ thống.");
            }

            if (booking.Status != (int)BookingStatus.Confirmed)
            {
                return (false, $"Vé này không tồn tại hoặc đã bị hủy. Trạng thái hiện tại: {((BookingStatus)booking.Status!).ToString()}");
            }

            // Bước 3: Lấy các BookingSeats (Vé từng ghế)
            var seats = booking.BookingSeats.ToList();
            if (!seats.Any())
            {
                 return (false, "Lỗi: Không tìm thấy ghế nào cho Booking này.");
            }

            // Kiểm tra xem vé đã được Check-in (Used) chưa
            // Giả sử: TicketStatus.Valid = 0 hoặc 1 tuỳ data seed. Thông thường là Valid.
            // Nếu tất cả ghế đã Check-in (Used = 1) -> báo lỗi đã sử dụng
            bool allUsed = seats.All(s => s.TicketStatus == (int)TicketStatus.Used);
            if (allUsed)
            {
                return (false, "Tất cả các vé của mã QR này đã được sử dụng (Checked-in).");
            }

            // Bước 4: Đánh dấu các ghế chưa sử dụng thành "Đã sử dụng"
            foreach (var seat in seats)
            {
                if (seat.TicketStatus != (int)TicketStatus.Used && seat.TicketStatus != (int)TicketStatus.Canceled)
                {
                    seat.TicketStatus = (int)TicketStatus.Used;
                }
            }

            _unitOfWork.BookingRepository.Update(booking);
            await _unitOfWork.SaveChangesAsync();

            // Lấy thông tin phim và giờ chiếu để trả về kết quả đẹp
            string movieTitle = booking.Showtime?.Movie?.Title ?? "Unknown Movie";
            string roomName = booking.Showtime?.Room?.RoomName ?? "Unknown Room";
            string seatList = string.Join(", ", seats.Select(s => $"{s.Seat?.SeatRow}{s.Seat?.SeatNumber}"));

            return (true, $"Thành công! Phim: {movieTitle} | Phòng: {roomName} | Ghế: {seatList}");
        }
    }
}
