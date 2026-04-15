using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Core.Interfaces.Services
{
    public interface IVietQRService
    {
        string GenerateQRUrlAsync(int bookingId, decimal totalAmount);
    }
}
