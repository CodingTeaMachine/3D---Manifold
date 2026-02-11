using Backend.Constants;

namespace Backend.Parts.ThreeOnTwoPneumaticMirroredValve;

public class StraightChamber : Chamber
{
    public StraightChamber() : base(nameof(StraightChamber))
    {
        ConnectionPort air = new() {Id = ThreeOnTwoChamberPortId.Air, PortSide = PortSide.Right};
        ConnectionPort managedPort = new() {Id= ThreeOnTwoChamberPortId.ManagedPort,  PortSide = PortSide.Left};
        ConnectionPort exhaust = new () {Id = ThreeOnTwoChamberPortId.Exhaust, PortSide =  PortSide.Right};
        
        Ports = [managedPort, exhaust, air];
        
        AddInternallyConnectedPorts([
            new KeyValuePair<ConnectionPort, ConnectionPort>(air, managedPort),
        ]);
    }
}