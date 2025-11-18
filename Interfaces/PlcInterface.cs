using PlcBackendApi.Entities;

namespace PlcBackendApi.Interfaces
{
    public interface IPlcService
    {
        public Task<Stb_Weight> ReadMachineData();
        
        public bool WriteCommand(string command);
    }
}