using Cinema.TcpServer.Handlers;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Cinema.TcpServer
{
    public class ClientHandler
    {
        private readonly TcpClient _client;
        private readonly IServiceProvider _services;
        public ClientHandler(TcpClient client, IServiceProvider services)
        {
            _client = client;
            _services = services;
        }

        public async Task HandleClientAsync()
        {
            using var stream = _client.GetStream();
            using var reader = new StreamReader(stream);
            // AutoFlush = true giúp gửi data đi ngay lập tức thay vì bị kẹt lại buffer
            using var writer = new StreamWriter(stream) { AutoFlush = true };
            try
            {
                while (true)
                {
                    var request = await reader.ReadLineAsync();
                    if (string.IsNullOrEmpty(request)) break;
                    Console.WriteLine($"[RECV] Lệnh từ Client: {request}");

                    // Phân loại logic ở hàm bên dưới
                    var response = await ProcessCommandAsync(request);

                    await writer.WriteLineAsync(response);
                    Console.WriteLine($"[SEND] Phản hồi: {response}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERR] Loi ket noi Client: {ex.Message}");
            }
            finally
            {
                _client.Close();
                Console.WriteLine("[INFO] Client da ngat ket noi.");
            }
        }

        private async Task<string> ProcessCommandAsync(string request)
        {
            // Các lệnh gửi lên theo dạng "KEYWORD|PARAM1|PARAM2"
            var parts = request.Split('|');
            var command = parts[0].ToUpper();
            try
            {
                switch (command)
                {
                    case "PING":
                            return JsonSerializer.Serialize(new { Status = "OK", Message = "PONG" });

                    case "LOGIN":
                        var autheHandler = _services.GetRequiredService<AuthHandler>();
                        return await autheHandler.HandleLoginAsync(parts);

                    case "VERIFY_TICKET":
                        var ticketHandler = _services.GetRequiredService<Cinema.TcpServer.Handlers.TicketHandler>();
                        return await ticketHandler.HandleVerifyTicketAsync(request);

                    case "GET_TODAY_SHOWTIMES":
                        var showtimeHandler = _services.GetRequiredService<Cinema.TcpServer.Handlers.ShowtimeHandler>();
                        return await showtimeHandler.HandleGetTodayShowtimesAsync();

                    case "GET_SHOWTIME_SEATS":
                        var showtimeSeatsHandler = _services.GetRequiredService<Cinema.TcpServer.Handlers.ShowtimeHandler>();
                        return await showtimeSeatsHandler.HandleGetShowtimeSeatsAsync(parts);

                    case "CREATE_OFFLINE_BOOKING":
                        var bookingHandler = _services.GetRequiredService<Cinema.TcpServer.Handlers.BookingHandler>();
                        // Lấy nguyên chuỗi JSON đằng sau "KEYWORD|"
                        var payload = request.Substring(command.Length + 1);
                        return await bookingHandler.HandleCreateOfflineBookingAsync(payload);

                    case "CONFIRM_OFFLINE_BOOKING":
                        var confirmBookingHandler = _services.GetRequiredService<Cinema.TcpServer.Handlers.BookingHandler>();
                        return await confirmBookingHandler.HandleConfirmOfflineBookingAsync(parts.Length > 1 ? parts[1] : "");

                    default:
                        return JsonSerializer.Serialize(new { Status = "ERROR", Message = $"Lệnh không tồn tại {command}" });
                }
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new { Status = "ERROR", Message = "Lỗi hệ thống Router: " +  ex.Message });
            }
        }
    }
}
