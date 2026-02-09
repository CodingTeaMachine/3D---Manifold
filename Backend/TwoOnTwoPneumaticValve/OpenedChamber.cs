using Backend.Constants;
using Backend.Parts;

namespace Backend.TwoOnTwoPneumaticValve;

public class OpenedChamber : Chamber
{
    public OpenedChamber() : base(nameof(OpenedChamber))
    {
        ConnectionPort air = new() {Id = "P", PortSide = PortSide.Bottom};
        ConnectionPort managedPort = new() {Id = "R", PortSide = PortSide.Top};

        Ports = [air, managedPort];
        InternallyConnectedPorts.Add(air, managedPort);
    }
}