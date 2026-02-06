using Backend.Constants;
using Backend.Parts;

namespace Backend.TowOnTwoPneumaticValve;

public class LockedChamber : Chamber
{
    public LockedChamber()
    {
        ConnectionPort air = new() {Id = "P", PortSide = PortSide.Bottom};
        ConnectionPort managedPort = new() {Id = "R", PortSide = PortSide.Top};

        Ports = [air, managedPort];
    }
}