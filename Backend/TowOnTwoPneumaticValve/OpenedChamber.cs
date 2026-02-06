using Backend.Constants;
using Backend.Parts;

namespace Backend.TowOnTwoPneumaticValve;

public class OpenedChamber : Chamber
{
    public OpenedChamber()
    {
        ConnectionPort air = new() {Id = "P", PortSide = PortSide.Bottom};
        ConnectionPort managedPort = new() {Id = "R", PortSide = PortSide.Top};

        Ports = [air, managedPort];
        InternallyConnectedPorts.Add(air, managedPort);
    }
}