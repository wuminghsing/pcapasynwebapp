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
            var sb = new StringBuilder();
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
                // 加入時間戳記
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                switch (tlvType)
                {
                    //case 0: // End of LLDPDU 
                      //  sb.AppendLine("End of LLDPDU"); 
                        //return sb.ToString(); // ✅ 只有在遇到 End TLV 才結束
                    case 1: // Chassis ID
                        //Console.WriteLine($"Source Name (Chassis ID): {BitConverter.ToString(value)}");
                        sb.AppendLine($"Chassis ID: {BitConverter.ToString(value)}");
                        break;
                    case 2: // Port ID
                        byte subtype = value[0];
                        string portId = Encoding.ASCII.GetString(value, 1, value.Length - 1);
                        //Console.WriteLine($"Port Subtype: {subtype}, Port ID: {portId}");
                        sb.AppendLine($"Port ID: {Encoding.ASCII.GetString(value)}");
                        break;
                    case 5: // System Name
                        //Console.WriteLine($"Source Name (System Name): {Encoding.ASCII.GetString(value)}");
                        sb.AppendLine($"System Name: {Encoding.ASCII.GetString(value)}");
                        break;
                    case 6: // System Description
                        //Console.WriteLine($"Source Description: {Encoding.ASCII.GetString(value)}");
                        sb.AppendLine($"Source Description: {Encoding.ASCII.GetString(value)}");
                        break;
                    default: 
                    sb.AppendLine($"TLV Type {tlvType}, Length {tlvLength}"); 
                    break;
                }

                if (tlvType == 0) break; // End of LLDPDU
            }
            return sb.ToString();
        }

        public static string ParseLldpTlv(byte[] payload)
        {
            var tlvList = new List<object>();
            int index = 0;
            while (index + 2 <= payload.Length)
            {
                ushort tlvHeader = (ushort)((payload[index] << 8) | payload[index + 1]);
                int type = (tlvHeader >> 9) & 0x7F;
                int length = tlvHeader & 0x1FF;
                index += 2;

                if (index + length > payload.Length) break;

                byte[] value = new byte[length];
                Array.Copy(payload, index, value, 0, length);
                index += length;

                string typeName = type switch
                {
                    0 => "End of LLDPDU",
                    1 => "Chassis ID",
                    2 => "Port ID",
                    3 => "Time To Live",
                    4 => "Port Description",
                    5 => "System Name",
                    6 => "System Description",
                    7 => "System Capabilities",
                    8 => "Management Address",
                    _ => $"TLV {type}"
                };

                string valStr = (type == 1 || type ==127 || type == 7 || type == 8) ? BitConverter.ToString(value) : Encoding.ASCII.GetString(value);

                // 加入時間戳記
                //string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                tlvList.Add(new { type = typeName, value = valStr });

                if (type == 0) break; // ✅ 只有遇到 End TLV 才結束
                //return System.Text.Json.JsonSerializer.Serialize(new { timestamp, type = typeName, value = valStr });
            }

            return System.Text.Json.JsonSerializer.Serialize(tlvList);
        }

    }
}
