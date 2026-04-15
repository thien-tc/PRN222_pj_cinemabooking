
using Cinema.Core.DomainServices;
using Cinema.Core.Interfaces.Repositories;
using Cinema.Core.Interfaces.Services;
using Cinema.Infrastructure.Data;
using Cinema.Infrastructure.Repositories;
using Cinema.TcpServer.Handlers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Cinema.TcpServer
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            Console.Title = "Cinema Internal Server (TCP)";
            var services = new ServiceCollection();

            var config = new ConfigurationBuilder()
           .SetBasePath(AppContext.BaseDirectory)
           .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
           .Build();

            services.AddDbContext<CinemaBookingDBContext>(options =>
               options.UseSqlServer(config.GetConnectionString("CinemaBookingDB")));

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            //DI các Services cần thiết từ tầng Application
            services.AddSingleton<IConfiguration>(config);
            services.AddScoped<IQRCodeService, Cinema.Infrastructure.ExternalService.QRCodeService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITicketService, TicketService>();
            services.AddScoped<IShowtimeService, ShowtimeService>();
            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<IVietQRService, Cinema.Infrastructure.ExternalService.VietQRService>();


            // dddangw kys Handler
            services.AddScoped<AuthHandler>();
            services.AddScoped<Cinema.TcpServer.Handlers.TicketHandler>();
            services.AddScoped<Cinema.TcpServer.Handlers.ShowtimeHandler>();
            services.AddScoped<Cinema.TcpServer.Handlers.BookingHandler>();

            var serviceProvider = services.BuildServiceProvider();
            var tcpServer = new TcpServerListener(serviceProvider);
            await tcpServer.StartAsync(8888);

        }
    }
}