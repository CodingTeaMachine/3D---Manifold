using Backend.Constants;

namespace Backend.Parts.ThreeOnTwoPneumaticValve;

public class StraightChamber : Chamber
{
    public StraightChamber() : base(nameof(StraightChamber))
    {
        ConnectionPort air = new() {Id = ThreeOnTwoChamberPortId.Air, PortSide = PortSide.Left};
        ConnectionPort managedPort = new() {Id= ThreeOnTwoChamberPortId.ManagedPort,  PortSide = PortSide.Right};
        ConnectionPort exhaust = new () {Id = ThreeOnTwoChamberPortId.Exhaust, PortSide =  PortSide.Left};
        
        Ports = [air, managedPort, exhaust];
        
        AddInternallyConnectedPorts([
            new KeyValuePair<ConnectionPort, ConnectionPort>(air, managedPort),
        ]);
    }
}