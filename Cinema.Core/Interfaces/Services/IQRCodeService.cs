using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Core.Interfaces.Services
{
     public interface IQRCodeService
    {
        string GenerateQRCodeBase64(string text);
        string GenerateSecureTicketCode(int bookingId, int userId);
        bool ValidateTicketCode(string qrText, out int bookingId);
    }
}
