using Backend.Constants;
using Backend.Parts;

namespace Backend.ThreeOnTwoPneumaticValve;

public class StraightChamber : Chamber
{
    public StraightChamber()
    {
        Id = nameof(StraightChamber);
        
        ConnectionPort air = new() {Id = "P", PortSide = PortSide.Left};
        ConnectionPort managedPort = new() {Id= "A",  PortSide = PortSide.Right};
        ConnectionPort exhaust = new () {Id = "R", PortSide =  PortSide.Left};
        
        Ports = [air, managedPort, exhaust];
        
        InternallyConnectedPorts.Add(air, managedPort);
    }
}