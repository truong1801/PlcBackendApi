using System;
using Microsoft.Extensions.Configuration;
using PlcBackendApi.Entities;
using PlcBackendApi.Interfaces;
using HslCommunication;
using HslCommunication.Profinet.Melsec; 

namespace PlcBackendApi.Services
{
    public class MitsubishiPlcService : IPlcService
    {
        private readonly MelsecMcAsciiNet _plc;
        private readonly string _ipAddress;

        public MitsubishiPlcService(IConfiguration config)
        {
           _ipAddress = config["PlcSettings:IpAddress"];
            var portString = config["PlcSettings:Port"];
           int port = string.IsNullOrEmpty(portString) ? 6000 : int.Parse(portString);
            
            _plc = new MelsecMcAsciiNet(_ipAddress, port);

            _plc.NetworkNumber = 0x00;
            _plc.NetworkStationNumber = 0x00;
            _plc.ConnectTimeOut = 2000;
        }


public Stb_Weight ReadMachineData()
{
    try
    {
        var connect = _plc.ConnectServer();
        if (!connect.IsSuccess)
            return new Stb_Weight { MachineId = "Lỗi kết nối TCP: " + connect.Message };

        var readD0 = _plc.ReadFloat("D8280");

        if (!readD0.IsSuccess)
        {
            _plc.ConnectClose();
            return new Stb_Weight { MachineId = "Lỗi đọc D0: " + readD0.Message };
        }

        float d0 = readD0.Content;

        return new Stb_Weight
        {
            MachineId = "Weight_Line13",
            Value  = d0,
            Timestamp = DateTime.Now
        };
    }
    catch (Exception ex)
    {
        return new Stb_Weight { MachineId = "Exception: " + ex.Message };
    }
}


        public bool WriteCommand(string command)
        {
            try
            {
                _plc.ConnectServer();

                if (command == "START")
                {
                    _plc.Write("D200", (short)1);
                    _plc.ConnectClose();
                    return true;
                }
                else if (command == "STOP")
                {
                    _plc.Write("D200", (short)0);
                    _plc.ConnectClose();
                    return true;
                }
                
                _plc.ConnectClose();
                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}