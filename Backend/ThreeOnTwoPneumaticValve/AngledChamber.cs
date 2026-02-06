using Backend.Constants;
using Backend.Parts;

namespace Backend.ThreeOnTwoPneumaticValve;

public class AngledChamber : Chamber
{
    public AngledChamber()
    {
        ConnectionPort air = new() {Id = "P", PortSide = PortSide.Right};
        ConnectionPort managedPort = new() {Id= "A",  PortSide = PortSide.Left};
        ConnectionPort exhaust = new () {Id = "R", PortSide =  PortSide.Right};
        
        Ports = [air, managedPort, exhaust];
        
        InternallyConnectedPorts.Add(managedPort, exhaust);
    }
}