using Microsoft.Extensions.Hosting;
using DigitalTwinSimulator.Models;

namespace DigitalTwinSimulator.Services
{
    public class MachineSimulatorService : BackgroundService
    {
        private readonly Random _random = new();
        private readonly SensorDataState? _state;
        private readonly ILogger<MachineSimulatorService> _logger;

        public MachineSimulatorService(SensorDataState state, ILogger<MachineSimulatorService> logger)
        {
            _state = state;
            _logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                // Simulate machine data generation
                var sensorData = new SensorData
                { 
                    Timestamp = DateTime.UtcNow,
                    Temperature = NextDouble(20, 100),
                    Pressure = NextDouble(1, 10),
                    Vibration = NextDouble(0, 5),
                    Rpm = _random.Next(1000, 5000)
                };


                // update the shared state
                _state.CurrentData = sensorData;

                // Log the generated sensor data
                if (sensorData != null)
                {
                    _logger.LogInformation(
                        "Time: {Timestamp:HH:mm:ss} | Temp: {Temperature:F2} °C | Pressure: {Pressure:F2} bar | Vibration: {Vibration:F2} mm/s | RPM: {Rpm}",
                        sensorData.Timestamp,
                        sensorData.Temperature,
                        sensorData.Pressure,
                        sensorData.Vibration,
                        sensorData.Rpm
                        );
                }
                // Wait for a short period before generating the next data point
                await Task.Delay(2000, stoppingToken);
            }
        }

        // Generates a random double value between the specified min and max values
        private double NextDouble(double min, double max)
        {
            return min + _random.NextDouble() * (max - min);
        }
    }
}
