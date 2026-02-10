using Backend.Constants;

namespace Backend.Parts.TwoOnTwoPneumaticValve;

public class LockedChamber : Chamber
{
    public LockedChamber() : base(nameof(LockedChamber))
    {
        ConnectionPort air = new() {Id = TwoOnTwoChamberPortId.Air, PortSide = PortSide.Bottom};
        ConnectionPort managedPort = new() {Id = TwoOnTwoChamberPortId.ManagedPort, PortSide = PortSide.Top};

        Ports = [air, managedPort];
    }
}