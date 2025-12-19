using PacketDotNet;
using SharpPcap;
using System;
using System.Text;

namespace PcapAsynWebApp.Model
{
    public class LldpParser
    {
        public static string ParseLldp(byte[] data)
        {
            int index = 0;
            string extPackageData="";
            while (index + 2 < data.Length)
            {
                // TLV header: 2 bytes
                ushort tlvHeader = (ushort)((data[index] << 8) | data[index + 1]);
                int tlvType = (tlvHeader >> 9) & 0x7F;   // 前7位是Type
                int tlvLength = tlvHeader & 0x1FF;       // 後9位是Length
                index += 2;

                if (index + tlvLength > data.Length) break;
                byte[] value = new byte[tlvLength];
                Array.Copy(data, index, value, 0, tlvLength);
                index += tlvLength;

                switch (tlvType)
                {
                    case 1: // Chassis ID
                        //Console.WriteLine($"Source Name (Chassis ID): {BitConverter.ToString(value)}");
                        extPackageData += $"Source Name (Chassis ID): {BitConverter.ToString(value)}";
                        break;
                    case 2: // Port ID
                        byte subtype = value[0];
                        string portId = Encoding.ASCII.GetString(value, 1, value.Length - 1);
                        //Console.WriteLine($"Port Subtype: {subtype}, Port ID: {portId}");
                        extPackageData += $"Port Subtype: {subtype}, Port ID: {portId}";
                        break;
                    case 5: // System Name
                        //Console.WriteLine($"Source Name (System Name): {Encoding.ASCII.GetString(value)}");
                        extPackageData += $"Source Name (System Name): {Encoding.ASCII.GetString(value)}";
                        break;
                    case 6: // System Description
                        //Console.WriteLine($"Source Description: {Encoding.ASCII.GetString(value)}");                        extPackageData += $"Source Name (System Name): {Encoding.ASCII.GetString(value)}";
                        extPackageData += $"Source Description: {Encoding.ASCII.GetString(value)}";
                        break;
                }

                if (tlvType == 0) break; // End of LLDPDU
            }
            return extPackageData;
        }
    }
}
