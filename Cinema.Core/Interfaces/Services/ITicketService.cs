using System.Threading.Tasks;

namespace Cinema.Core.Interfaces.Services
{
    public interface ITicketService
    {
        Task<(bool IsSuccess, string Message)> VerifyAndCheckInTicketAsync(string qrText);
    }
}
