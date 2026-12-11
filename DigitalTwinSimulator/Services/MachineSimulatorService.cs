using DigitalTwinSimulator.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace DigitalTwinSimulator.Services
{
    public class MachineSimulatorService : BackgroundService
    {
        private readonly Random _random = new();
        private readonly SensorDataState? _state;
        private readonly ILogger<MachineSimulatorService> _logger;
        private readonly IOptions<SimulatorOptions> _options;
        public MachineSimulatorService(SensorDataState state, ILogger<MachineSimulatorService> logger, IOptions<SimulatorOptions> options)
        {
            _state = state;
            _logger = logger;
            _options = options;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                // Simulate machine data generation
                var sensorData = new SensorData
                {
                    Temperature = Math.Round(NextDouble((double)_options.Value.Temperature.Min, (double)_options.Value.Temperature.Max), 2),
                    Pressure = Math.Round(NextDouble((double)_options.Value.Pressure.Min, (double)_options.Value.Pressure.Max),2),
                    Vibration = Math.Round(NextDouble((double)_options.Value.Vibration.Min, (double)_options.Value.Vibration.Max), 2),
                    Rpm = _random.Next((int)_options.Value.Rpm.Min, (int)_options.Value.Rpm.Max)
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
                await Task.Delay(TimeSpan.FromSeconds(_options.Value.IntervalSeconds), stoppingToken);
            }
        }

        // Generates a random double value between the specified min and max values
        private double NextDouble(double min, double max)
        {
            return min + _random.NextDouble() * (max - min);
        }
    }
}
