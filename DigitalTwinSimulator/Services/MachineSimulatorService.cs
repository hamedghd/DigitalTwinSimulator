using DigitalTwinSimulator.Data;
using DigitalTwinSimulator.Models;
using Microsoft.EntityFrameworkCore;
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
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        // The simulator needs to remember the last value of each sensor to simulate a more realistic behavior.
        private double _temperature;
        private double _pressure;
        private double _vibration;
        private double _rpm;

        public MachineSimulatorService(
            SensorDataState state, 
            ILogger<MachineSimulatorService> logger, 
            IOptions<SimulatorOptions> options,
            IDbContextFactory<AppDbContext> dbFactory)
        {
            _state = state;
            _logger = logger;
            _options = options;
            _dbFactory = dbFactory;

            // Initialize the sensor values to the midpoint of their respective ranges
            _temperature = (_options.Value.Temperature.Min + _options.Value.Temperature.Max) / 2;
            _pressure = (_options.Value.Pressure.Min + _options.Value.Pressure.Max) / 2;
            _vibration = (_options.Value.Vibration.Min + _options.Value.Vibration.Max) / 2;
            _rpm = (_options.Value.Rpm.Min + _options.Value.Rpm.Max) / 2;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                // Update the sensor values using the NextValue method to simulate realistic changes
                _temperature = NextValue(_temperature, _options.Value.Temperature);
                _pressure = NextValue(_pressure, _options.Value.Pressure);
                _vibration = NextValue(_vibration, _options.Value.Vibration);
                _rpm = NextValue(_rpm, _options.Value.Rpm);

                // Simulate machine data generation
                var sensorData = new SensorData
                {
                    Timestamp = DateTime.UtcNow,
                    Temperature = Math.Round(_temperature, 2),
                    Pressure = Math.Round(_pressure, 2),
                    Vibration = Math.Round(_vibration, 2),
                    Rpm = (int)_rpm,                
                    Status = GetStatus(_temperature, _vibration)};


                // update the shared state
                _state.CurrentData = sensorData;

                try
                {
                    // Create a short-lived DbContext, save the reading, dispose it
                    await using var db = await _dbFactory.CreateDbContextAsync(stoppingToken);
                    db.SensorReadings.Add(sensorData);
                    await db.SaveChangesAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    // A database problem should not stop the simulator
                    _logger.LogError(ex, "Could not save the sensor reading");
                }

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
                    _logger.LogWarning("Machine status: {Status}", sensorData.Status);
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

        private double NextValue(double current, ValueRange range)
        {
            // The biggest allowed change in one step
            double maxStep = (range.Max - range.Min) * _options.Value.MaxChangePercent / 100;

            // _random.NextDouble() is between 0 and 1.
            // Multiplying by 2 and subtracting 1 turns it into a number between -1 and +1,
            // so the value can go both up and down.
            double change = (_random.NextDouble() * 2 - 1) * maxStep;

            // Math.Clamp keeps the result between Min and Max
            return Math.Clamp(current + change, range.Min, range.Max);

        }

        // Decides the machine status from the current values
        private MachineStatus GetStatus(double temperature, double vibration)
        {
            // Check the most serious case first
            if (temperature >= _options.Value.TemperatureFault || vibration >= _options.Value.VibrationFault)
            {
                return MachineStatus.Fault;
            }

            // Check the less serious case afterwards
            if (temperature >= _options.Value.TemperatureWarning || vibration >= _options.Value.VibrationWarning)
            {
                return MachineStatus.Warning;
            }
            return MachineStatus.Running;
        }
    }
}
