using Backend.Constants;

namespace Backend.Parts.ThreeOnTwoPneumaticMirroredValve;

public class AngledChamber : Chamber
{
    public AngledChamber() : base(nameof(AngledChamber))
    {
        ConnectionPort air = new() {Id = ThreeOnTwoChamberPortId.Air, PortSide = PortSide.Right};
        ConnectionPort exhaust = new () {Id = ThreeOnTwoChamberPortId.Exhaust, PortSide =  PortSide.Right};
        
        ConnectionPort managedPort = new() {Id= ThreeOnTwoChamberPortId.ManagedPort,  PortSide = PortSide.Left};
        
        Ports = [managedPort, exhaust, air];
        
        AddInternallyConnectedPorts([
            new KeyValuePair<ConnectionPort, ConnectionPort>(managedPort, exhaust),
        ]);
    }
}