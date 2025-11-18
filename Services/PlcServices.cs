using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using PlcBackendApi.Entities;
using PlcBackendApi.Interfaces;

// McpX
using McpXLib;
using McpXLib.Enums;

namespace PlcBackendApi.Services
{
    public class MitsubishiPlcService : IPlcService, IDisposable
    {
        private readonly McpX _plc;
        private readonly string _ipAddress;
        private readonly int _port;
        private bool _disposed;

        public MitsubishiPlcService(IConfiguration config)
        {
            _ipAddress = config["PlcSettings:IpAddress"];
            var portString = config["PlcSettings:Port"];
            _port = string.IsNullOrEmpty(portString) ? 6000 : int.Parse(portString);

            _plc = new McpX(_ipAddress, _port, isAscii: true, isUdp: false);
        }

        public Task<Stb_Weight> ReadMachineData()
        {
            try
            {
                float weight = _plc.Read<float>(Prefix.D, "8280");

                var result = new Stb_Weight
                {
                    MachineId = "Weight_Line13",
                    Value     = weight,
                    Timestamp = DateTime.Now
                };

                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                var errorResult = new Stb_Weight
                {
                    MachineId = "Exception: " + ex.Message,
                    Value     = float.NaN,
                    Timestamp = DateTime.Now
                };

                return Task.FromResult(errorResult);
            }
        }

        public bool WriteCommand(string command)
        {
            try
            {
                switch (command)
                {
                    case "START":
                        _plc.Write<short>(Prefix.D, "200", 1);
                        return true;

                    case "STOP":
                        _plc.Write<short>(Prefix.D, "200", 0);
                        return true;

                    default:
                        return false;
                }
            }
            catch
            {
                return false;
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
