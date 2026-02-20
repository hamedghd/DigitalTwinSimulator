using Microsoft.AspNetCore.SignalR;

namespace DigitalTwinSimulator.Hubs;

/// <summary>
/// STEP 1 — Learning Hub.
///
/// This hub currently does NOTHING.
/// It only allows clients to connect.
///
/// Later:
/// - machines broadcast data
/// - clients subscribe machines
///
/// Think:
/// Hub = realtime meeting room.
/// </summary>
public class MachineHub : Hub
{

}