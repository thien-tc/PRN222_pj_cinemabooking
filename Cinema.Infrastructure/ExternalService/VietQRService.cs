using Cinema.Core.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Cinema.Infrastructure.ExternalService
{
    public class VietQRService : IVietQRService
    {
        private readonly string  _bankCode;
        private readonly string _accountNumber;
        private readonly string _accountName;

        public VietQRService(IConfiguration config)
        {
            _bankCode = config["VietQR:BankCode"] ?? "TPB";
            _accountNumber = config["VietQR:AccountNumber"] ?? "";
            _accountName = config["VietQR:AccountName"] ?? "";
        }


        public string GenerateQRUrlAsync(int bookingId, decimal totalAmount)
        {
            var addInfo = $"DV{bookingId:D6}";

            return $"https://img.vietqr.io/image/{_bankCode}-{_accountNumber}-compact.png"
                 + $"?amount={(int)totalAmount}"
                 + $"&addInfo={HttpUtility.UrlEncode(addInfo)}"
                 + $"&accountName={HttpUtility.UrlEncode(_accountName)}";
        }
    }
}
