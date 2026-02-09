using Backend.Constants;
using Backend.Parts;

namespace Backend.TwoOnTwoPneumaticValve;

public class LockedChamber : Chamber
{
    public LockedChamber() : base(nameof(LockedChamber))
    {
        ConnectionPort air = new() {Id = "P", PortSide = PortSide.Bottom};
        ConnectionPort managedPort = new() {Id = "R", PortSide = PortSide.Top};

        Ports = [air, managedPort];
    }
}