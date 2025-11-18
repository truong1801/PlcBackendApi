using PlcBackendApi.Entities;

namespace PlcBackendApi.Interfaces
{
    public interface IPlcService
    {
        public Stb_Weight ReadMachineData();
        
        public bool WriteCommand(string command);
    }
}