using Cinema.Core.Interfaces.Services;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace Cinema.TcpServer.Handlers
{
    public class TicketHandler
    {
        private readonly ITicketService _ticketService;

        public TicketHandler(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        public async Task<string> HandleVerifyTicketAsync(string request)
        {
            var commandLength = "VERIFY_TICKET".Length;
            if (request.Length <= commandLength + 1)
            {
                return JsonSerializer.Serialize(new { Status = "ERROR", Message = "Lệnh không hợp lệ. Vui lòng cung cấp mã QR." });
            }

            string qrText = request.Substring(commandLength + 1);

            try
            {
                var result = await _ticketService.VerifyAndCheckInTicketAsync(qrText);
                if (result.IsSuccess)
                {
                    return JsonSerializer.Serialize(new
                    {
                        Status = "OK",
                        Message = result.Message
                    });
                }
                else
                {
                    return JsonSerializer.Serialize(new
                    {
                        Status = "ERROR",
                        Message = result.Message
                    });
                }
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new { Status = "ERROR", Message = "Lỗi hệ thống: " + ex.Message });
            }
        }
    }
}
