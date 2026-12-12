using DigitalTwinSimulator.Models;
using Microsoft.Extensions.Options;

namespace DigitalTwinSimulator.Services
{
    public class SensorDataState
    {
        // Backing field for the CurrentData property
        private SensorData? _currentData;

        // Event to notify subscribers when new data is available
        public event Action? OnChange;

        // The list of the most recent readings (oldest first, newest last)
        private readonly List<SensorData> _history = new();

        // Only one thread at a time may enter a "lock (_lock)" block.
        // It protects _history and _currentData from being changed
        // by the simulator while the UI is reading them.
        private readonly object _lock = new();

        // Maximum number of readings we keep (comes from appsettings.json)
        private readonly int _historySize;

        // .NET injects the options here, because this class is registered
        // in Program.cs and IOptions<SimulatorOptions> is available everywhere.
        public SensorDataState(IOptions<SimulatorOptions> options)
        {
            // Math.Max makes sure we always keep at least 1 reading,
            // even if someone sets HistorySize to 0 or a negative number.
            _historySize = Math.Max(1, options.Value.HistorySize);
        }


        // The latest reading. Reading and writing both use the lock,
        // so a thread never sees a half-finished update.
        public SensorData? CurrentData
        {
            get
            {
                lock (_lock)
                {
                    return _currentData;
                }
            }
            set
            {
                lock (_lock)
                {
                    _currentData = value;

                    if (value != null)
                    {
                        // Add the new reading at the end of the list
                        _history.Add(value);

                        // If the list is too long, remove the oldest readings
                        // (index 0 is the oldest one)
                        while (_history.Count > _historySize)
                        {
                            _history.RemoveAt(0);
                        }
                    }
                }

                // Notify subscribers OUTSIDE the lock. Their code may take
                // a while, or may call back into this class, and running it
                // while holding the lock could block other threads or deadlock.
                NotifyStateChanged();
            }
        }

        // Returns a COPY of the history. The caller (the dashboard) can loop
        // over it safely, even if the simulator adds a new reading meanwhile.
        public IReadOnlyList<SensorData> GetHistory()
        {
            lock (_lock)
            {
                return _history.ToList();
            }
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
