using Cinema.Core.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Infrastructure.ExternalService
{
    public class QRCodeService: IQRCodeService
    {
        private readonly string _secretKey;
        
        public QRCodeService(IConfiguration config)
        {
            _secretKey = config["Jwt:Key"] ?? "MySecretKeyForQRCode_12345";
        }

        public string GenerateQRCodeBase64(string text)
        {
            using var qrGenerator = new QRCodeGenerator();
            // ECCLevel.Q cho phép mã QR vẫn đọc được nếu bị che khuất 25%
            using var qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrCodeData);
            byte[] qrCodeBytes = qrCode.GetGraphic(20);
            return $"data:image/png;base64,{Convert.ToBase64String(qrCodeBytes)}";
        }

        public string GenerateSecureTicketCode(int bookingId, int userId)
        {
            var rawText = $"{bookingId}|{userId}";
            var hash = GenerateHash(rawText);
            return $"{rawText}|{hash}";
        }

        public bool ValidateTicketCode(string qrText, out int bookingId)
        {
            bookingId = 0;
            if (string.IsNullOrEmpty(qrText)) return false;
            var parts = qrText.Split('|');
            if (parts.Length != 3) return false; // Sai format
            var bIdStr = parts[0];
            var uIdStr = parts[1];
            var providedHash = parts[2];
            var expectedHash = GenerateHash($"{bIdStr}|{uIdStr}");
            if (expectedHash == providedHash && int.TryParse(bIdStr, out bookingId))
            {
                return true;
            }
            return false;
        }

        private string GenerateHash(string text)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_secretKey));
            var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(text));
            return Convert.ToBase64String(hashBytes);
        }
    }
}
