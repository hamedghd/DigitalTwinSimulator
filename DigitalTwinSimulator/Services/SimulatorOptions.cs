public class SimulatorOptions
{
    public int IntervalSeconds { get; set; } = 2;
    public int HistorySize { get; set; } = 60;
    public ValueRange Temperature { get; set; } = new() { Min = 20, Max = 100 };
    public ValueRange Pressure { get; set; } = new() { Min = 1, Max = 10 };
    public ValueRange Vibration { get; set; } = new() { Min = 0, Max = 5 };
    public ValueRange Rpm { get; set; } = new() { Min = 1000, Max = 5000 };
    public double MaxChangePercent { get; set; } = 5;

}

public class ValueRange
{
    public double Min { get; set; }
    public double Max { get; set; }
}