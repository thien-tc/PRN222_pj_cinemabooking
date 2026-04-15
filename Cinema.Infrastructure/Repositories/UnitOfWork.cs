using Cinema.Core.Entities;
using Cinema.Core.Interfaces.Repositories;
using Cinema.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CinemaBookingDBContext _context;
        public IMovieRepository MovieRepository { get; private set; }
        public IBookingRepository BookingRepository { get; private set; }
        public IShowtimeRepository ShowtimeRepository { get; private set; }
        public ISeatRepository SeatRepository { get; private set; }
        public IBookingSeatRepository BookingSeatRepository { get; private set; }
        public IGenreRepository GenreRepository { get; private set; }
        public IMovieReviewRepository MovieReviewRepository { get; private set; }
        public INotificationRepository NotificationRepository { get; private set; }
        public IPaymentRepository PaymentRepository { get; private set; }
        public IPromotionRepository PromotionRepository { get; private set; }
        public IRoleRepository RoleRepository { get; private set; }
        public IRoomRepository RoomRepository { get; private set; }
        public ISeatHoldRepository SeatHoldRepository { get; private set; }
        public ISeatPriceRepository SeatPriceRepository { get; private set; }
        public ISystemLogRepository SystemLogRepository { get; private set; }
        public IUserRepository UserRepository { get; private set; }



        public UnitOfWork(CinemaBookingDBContext context)
        {
            _context = context;
            MovieRepository = new MovieRepository(_context);
            BookingRepository = new BookingRepository(_context);
            ShowtimeRepository = new ShowtimeRepository(_context);
            SeatRepository = new SeatRepository(_context);
            BookingSeatRepository = new BookingSeatRepository(_context);
            GenreRepository = new GenreRepository(_context);
            MovieReviewRepository = new MovieReviewRepository(_context);
            NotificationRepository = new NotificationRepository(_context);
            PaymentRepository = new PaymentRepository(_context);
            PromotionRepository = new PromotionRepository(_context);
            RoleRepository = new RoleRepository(_context);
            RoomRepository = new RoomRepository(_context);
            SeatHoldRepository = new SeatHoldRepository(_context);
            SeatPriceRepository = new SeatPriceRepository(_context);
            SystemLogRepository = new SystemLogRepository(_context);
            UserRepository = new UserRepository(_context);

        }
        public int SaveChanges()
        {
            return _context.SaveChanges();
        }
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
