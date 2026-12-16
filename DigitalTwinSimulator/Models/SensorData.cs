namespace DigitalTwinSimulator.Models
{
    public class SensorData
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public double Temperature { get; set; }
        public double Pressure { get; set; }
        public double Vibration { get; set; }
        public int Rpm { get; set; }
        public MachineStatus Status { get; set; } = MachineStatus.Running;
    }
}
