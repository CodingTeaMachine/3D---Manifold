using Backend.Constants;
using Backend.Parts;

namespace Backend.ThreeOnTwoPneumaticValve;

public class AngledChamber : Chamber
{
    public AngledChamber()
    {
        Id = nameof(AngledChamber);
        
        ConnectionPort air = new() {Id = "P", PortSide = PortSide.Left};
        ConnectionPort managedPort = new() {Id= "A",  PortSide = PortSide.Right};
        ConnectionPort exhaust = new () {Id = "R", PortSide =  PortSide.Left};
        
        Ports = [air, managedPort, exhaust];
        
        InternallyConnectedPorts.Add(managedPort, exhaust);
    }
}