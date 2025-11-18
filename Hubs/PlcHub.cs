using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace PlcBackendApi.Hubs
{
    public class PlcHub: Hub
    {
   public async Task BroadcastWeight (object data)
    {
        await Clients.All.SendAsync("weightUpdated", data);
    }
    }
 
}