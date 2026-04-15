using Cinema.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Core.Interfaces.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        // khai báo các repository cụ thể ở đây nếu cần (kế thừa từ IRepository<T>)
        IMovieRepository MovieRepository { get; }
        IBookingRepository BookingRepository { get; }
        IShowtimeRepository ShowtimeRepository { get; }
        ISeatRepository SeatRepository { get; }
        IBookingSeatRepository BookingSeatRepository { get; }
        IGenreRepository GenreRepository { get; }
        IMovieReviewRepository MovieReviewRepository { get; }
        INotificationRepository NotificationRepository { get; }
        IPaymentRepository PaymentRepository { get; }
        IPromotionRepository PromotionRepository { get; }
        IRoleRepository RoleRepository { get; }
        IRoomRepository RoomRepository { get; }
        ISeatHoldRepository SeatHoldRepository { get; }
        ISeatPriceRepository SeatPriceRepository { get; }
        ISystemLogRepository SystemLogRepository { get; }
        IUserRepository UserRepository { get; }

        Task<int> SaveChangesAsync();
        int SaveChanges();
    }
}
