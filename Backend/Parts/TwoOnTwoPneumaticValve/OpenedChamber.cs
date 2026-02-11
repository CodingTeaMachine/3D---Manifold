using Backend.Constants;

namespace Backend.Parts.TwoOnTwoPneumaticValve;

public class OpenedChamber : Chamber
{
    public OpenedChamber() : base(nameof(OpenedChamber))
    {
        ConnectionPort managedPort = new() {Id =  TwoOnTwoChamberPortId.ManagedPort, PortSide = PortSide.Top};
        ConnectionPort air = new() {Id = TwoOnTwoChamberPortId.Air, PortSide = PortSide.Bottom};

        Ports = [air, managedPort];
        
        AddInternallyConnectedPorts([
            new KeyValuePair<ConnectionPort, ConnectionPort>(air, managedPort),
        ]);
    }
}