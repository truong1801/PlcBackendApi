using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using PlcBackendApi.Entities;
using PlcBackendApi.Interfaces;

using MCProtocol;

namespace PlcBackendApi.Services
{
    public class MitsubishiPlcService : IPlcService
    {
        // private readonly string _ipAddress;
        // private readonly int _port;
        
        public async Task<Stb_Weight> ReadMachineData()
        {
            try
            {
                  PLCData.PLC = new Mitsubishi.McProtocolTcp("192.168.112.206", 6008, Mitsubishi.McFrame.MC3E);
                  await PLCData.PLC.Open();
                var task  = PLCData.PLC.ReadDeviceBlock(Mitsubishi.PlcDeviceType.D, 8280, 2);
                byte[] rawBytes;
        if (task is Task<byte[]> taskObj) 
        {
             rawBytes = taskObj.GetAwaiter().GetResult();
        }
        else 
        {
             rawBytes = (byte[])(object)task;
        }
                float finalValue = 0f;

                if (rawBytes != null && rawBytes.Length == 4)
                {
                    finalValue = BitConverter.ToSingle(rawBytes, 0);
                }

                Console.WriteLine("run here:" + finalValue);

                return new Stb_Weight
                {
                    MachineId = "Weight_Line13",
                    Value = finalValue,
                    Timestamp = DateTime.Now,
                    CreatedAt = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                try { PLCData.PLC.Close(); } catch { }
                
                Console.WriteLine($"Lỗi PLC: {ex.Message}");
                return new Stb_Weight { MachineId = "ERROR", Value = 0 };
            }
        }

        public bool WriteCommand(string command)
        {
            return true;
            // try
            // {
            //       PLCData.PLC = new Mitsubishi.McProtocolTcp("192.168.112.206", 6008, Mitsubishi.McFrame.MC3E);
            //       await PLCData.PLC.Open();

            //     if (command == "START")
            //     {
            //         // Ghi số 1 vào D200
            //         byte[] val = BitConverter.GetBytes((short)1);
            //          PLCData.PLC.WriteDeviceBlock(PlcDeviceType.D, 200, 1, val);
            //     }
            //     else if (command == "STOP")
            //     {
            //         byte[] val = BitConverter.GetBytes((short)0);
            //          PLCData.PLC.WriteDeviceBlock(PlcDeviceType.D, 200, 1, val);
            //     }
            //      PLCData.PLC.Close();
            //     return true;
            // }
            // catch
            // {
            //     try {  PLCData.PLC.Close(); } catch { }
            //     return false;
            // }
        }
    }
}