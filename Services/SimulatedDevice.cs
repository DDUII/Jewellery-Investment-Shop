using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Assignment.Models;
using Microsoft.Azure.Devices.Client;

namespace Assignment.Services
{
    public class SimulatedDeviceService
    {
        private static DeviceClient _deviceClient;
        private static readonly TransportType _transportType = TransportType.Mqtt;
        private static string _connectionString = "HostName=YOUR_IOT_HUB.azure-devices.net;DeviceId=YOUR_DEVICE_ID;SharedAccessKey=WU9VUl9BWlVSRV9LRVk="; // Ensure to secure this string.

        public SimulatedDeviceService()
        {
            _deviceClient = DeviceClient.CreateFromConnectionString(_connectionString, _transportType);
        }

        public TelemetryData GenerateTelemetryData()
        {
            double minTemperature = 20;
            double minHumidity = 60;
            var rand = new Random();

            double currentTemperature = minTemperature + rand.NextDouble() * 15;
            double currentHumidity = minHumidity + rand.NextDouble() * 15;
            double currentLightLevel = rand.NextDouble() * 100;
            bool isMotionDetected = rand.Next(0, 2) == 0;
            bool isDoorOpen = rand.Next(0, 2) == 0;

            return new TelemetryData
            {
                Temperature = currentTemperature,
                Humidity = currentHumidity,
                LightLevel = currentLightLevel,
                MotionDetected = isMotionDetected,
                DoorStatus = isDoorOpen ? "Open" : "Closed"
            };
        }

        public async Task SendDataToIoTHubAsync(TelemetryData data)
        {
            string messageBody = JsonSerializer.Serialize(data);

            using var message = new Message(Encoding.ASCII.GetBytes(messageBody))
            {
                ContentType = "application/json",
                ContentEncoding = "utf-8",
            };

            await _deviceClient.SendEventAsync(message);
            Console.WriteLine($"{DateTime.Now} > Sending message: {messageBody}");
        }

        public async Task RunContinuousSimulationAsync(int maxCount = 10, int delayMilliseconds = 1000)
        {
            int currCount = 0;

            while (currCount < maxCount)
            {
                currCount++;

                TelemetryData data = GenerateTelemetryData();
                await SendDataToIoTHubAsync(data);

                Console.WriteLine($"Generated data at {DateTime.Now}: Temp = {data.Temperature}, Humidity = {data.Humidity}, Light = {data.LightLevel}, Motion = {data.MotionDetected}, Door = {data.DoorStatus}");

                await Task.Delay(delayMilliseconds);
            }
        }

        public async Task CloseAsync()
        {
            await _deviceClient.CloseAsync();
        }
    }
}
