using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.TcpServer
{
    public class TcpServerListener
    {
        private readonly IServiceProvider _serviceProvider;
        private TcpListener _listener;

        public TcpServerListener(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task StartAsync(int port)
        {
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();
            Console.WriteLine($"[INFO] TCP Server dang lang nghe tai cong {port}...");
            while (true)
            {
                var client = await _listener.AcceptTcpClientAsync();
                Console.WriteLine($"[INFO] Client moi ket noi: {client.Client.RemoteEndPoint}");

                // Tạo một DI Scope riêng biệt cho mỗi Client
                // Điều này cực kì quan trọng để DbContext không bị dính chéo (Thread-safety)
                var scope = _serviceProvider.CreateScope();
                var handler = new ClientHandler(client, scope.ServiceProvider);

                _ = Task.Run(async () =>
                {
                    try
                    {
                        await handler.HandleClientAsync();
                    }
                    finally
                    {
                        scope.Dispose();
                    }
                });
            }
        }
    }
}
