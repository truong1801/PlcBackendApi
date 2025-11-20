using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using PlcBackendApi.Entities;
using PlcBackendApi.Interfaces;

// McpX
using McpXLib;
using McpXLib.Enums;
using MCProtocol;

namespace PlcBackendApi.Services
{
    public class MitsubishiPlcService : IPlcService, IDisposable
    {
        private readonly Mitsubishi.McProtocolTcp _plc;
        private readonly string _ipAddress;
        private readonly int _port;
        private bool _disposed;

        public MitsubishiPlcService(IConfiguration config)
        {
            _ipAddress = config["PlcSettings:IpAddress"];
            var portString = config["PlcSettings:Port"];
            _port = string.IsNullOrEmpty(portString) ? 6008 : int.Parse(portString);

            _plc = new Mitsubishi.McProtocolTcp(_ipAddress, _port, Mitsubishi.McFrame.MC3E);
        }


        public async Task<Stb_Weight> ReadMachineData()
        {
            try
            {
                PLCData<float> data =  new PLCData<float>(Mitsubishi.PlcDeviceType.D,8280,1);
                data.ReadData();
                float weight = data[0];

                var result = new Stb_Weight
                {
                    MachineId = "Weight_Line13",
                    Value = weight,
                    Timestamp = DateTime.Now
                };

                return result;
            }
            catch (Exception ex)
            {
                var errorResult = new Stb_Weight
                {
                    MachineId = "Exception: " + ex.Message,
                    Value     = float.NaN,
                    Timestamp = DateTime.Now
                };

                return errorResult;
            }
        }

        public void Dispose()
        {
            if (_disposed) return;

            _plc?.Dispose();
            _disposed = true;
        }
    }
}
