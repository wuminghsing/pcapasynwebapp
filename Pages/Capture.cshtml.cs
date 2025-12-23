using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using PcapAsynWebApp.Hubs;
using PcapAsynWebApp.Model;
using SharpPcap;
using PacketDotNet;
using System.Threading.Tasks;

namespace PcapAsynWebApp.Pages
{
    public class CaptureModel : PageModel
    {
        //public List<string> Packets { get; set; } = new List<string>();

        private readonly IHubContext<PacketHub> _hubContext;

        public CaptureModel(IHubContext<PacketHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public void OnGet()
        {
            
            var devices = CaptureDeviceList.Instance;
            if (devices.Count < 1) return;

            var device = devices[3]; // 選第一個介面
            var packageCount = 2;
            device.OnPacketArrival += (sender, e) =>
            {
                RawCapture rawCaptuer = e.GetPacket();
                var packet = Packet.ParsePacket(rawCaptuer.LinkLayerType, rawCaptuer.Data);
                var ethPacket = packet.Extract<EthernetPacket>();

                if (ethPacket != null && ethPacket.Type == EthernetType.Lldp) // 過濾 LLDP 封包
                {
                    var lldpData = ethPacket.PayloadPacket?.Bytes ?? ethPacket.Bytes.Skip(14).ToArray();
                    Task.Run(async () =>
                    {
                        //byte[] lldpData = ethernetPacket.PayloadData;
                        await _hubContext.Clients.All.SendAsync("ReceivePacket", LldpParser.ParseLldpTlv(lldpData));
                    });

                     if(packageCount==0){
                        //ViewData["TE"]= Packets;
                        device.StopCapture();
                        device.Close();
                    }
                    else packageCount--;
                }
            };        
            
            device.Open(DeviceModes.Promiscuous, 1000);
            device.StartCapture();
        }
    }
    
}
