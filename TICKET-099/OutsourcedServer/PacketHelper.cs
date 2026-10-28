using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace BattleArena
{
    public static class PacketHelper
    {
        private const int MAX_BODY = 8192;

        public static async Task SendAsync(Socket socket, object packet)
        {
            string json = JsonConvert.SerializeObject(packet);
            byte[] body = Encoding.UTF8.GetBytes(json);

            byte[] full = new byte[4 + body.Length];
            BitConverter.GetBytes(body.Length).CopyTo(full, 0);
            body.CopyTo(full, 4);

            int sent = 0;
            while (sent < full.Length)
            {
                sent += await socket.SendAsync(
                    new ArraySegment<byte>(
                        full, sent, full.Length - sent),
                    SocketFlags.None);
            }
        }

        public static async Task<string?> ReceiveAsync(Socket socket)
        {
            byte[] header = new byte[4];

            if (!await ReadExactAsync(socket, header, header.Length))
                return null;

            int bodyLength = BitConverter.ToInt32(header, 0);

            if (bodyLength <= 0 || bodyLength > MAX_BODY)
                return null;

            byte[] body = new byte[bodyLength];

            if (!await ReadExactAsync(socket, body, bodyLength))
                return null;

            return Encoding.UTF8.GetString(body, 0, bodyLength);
        }

        private static async Task<bool> ReadExactAsync(
            Socket socket, byte[] buffer, int size)
        {
            int read = 0;

            while (read < size)
            {
                int received = await socket.ReceiveAsync(
                    new ArraySegment<byte>(
                        buffer, read, size - read),
                    SocketFlags.None);

                if (received == 0)
                    return false;

                read += received;
            }

            return true;
        }
    }
}