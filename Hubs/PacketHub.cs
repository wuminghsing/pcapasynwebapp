using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace PcapAsynWebApp.Hubs
{
    public class PacketHub : Hub
    {
        public async Task SendPacket(string packetInfo)
        {
            await Clients.All.SendAsync("ReceivePacket", packetInfo);
        }
    }
}