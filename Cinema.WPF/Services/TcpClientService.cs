using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.WPF.Services
{
    public class TcpClientService
    {
        private TcpClient _client;
        private StreamReader _reader;
        private StreamWriter _writer;


        public async Task<bool> ConnectAsync(string ip = "127.0.0.1", int port = 8888)
        {
            try
            {
                _client = new TcpClient();
                await _client.ConnectAsync(ip, port);

                var stream = _client.GetStream();
                _reader = new StreamReader(stream);
                _writer = new StreamWriter(stream) { AutoFlush = true };

                return true; // Kết nối thành công
            }
            catch (Exception ex)
            {
                Console.WriteLine("Loi ket noi: " + ex.Message);
                return false;
            }
        }

        public async Task<string> SendCommandAsync(string command)
        {
            if (_client == null || !_client.Connected)
            {
                return "{\"Status\":\"ERROR\", \"Message\":\"Chua ket noi den Server\"}";
            }
            try
            {
                await _writer.WriteLineAsync(command);
                var response = await _reader.ReadLineAsync();
                return response;
            }
            catch (Exception ex)
            {
                return $"{{\"Status\":\"ERROR\", \"Message\":\"{ex.Message}\"}}";
            }
        }
        public void Disconnect()
        {
            if (_client != null)
            {
                _client.Close();
                _client = null;
            }
        }

    }
}
