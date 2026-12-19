using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Assignment.Services
{
    public class TelemetryHub : Hub
    {
        public async Task SendTemperatureUpdate(double temperature)
        {
            await Clients.All.SendAsync("ReceiveTemperatureUpdate", temperature);
        }

        public async Task SendHumidityUpdate(double humidity)
        {
            await Clients.All.SendAsync("ReceiveHumidityUpdate", humidity);
        }

        public async Task SendLightLevelUpdate(double lightLevel)
        {
            await Clients.All.SendAsync("ReceiveLightLevelUpdate", lightLevel);
        }

    }
}
