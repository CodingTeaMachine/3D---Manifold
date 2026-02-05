using Backend.Parts;

namespace Backend.TowOnTwoPneumaticValve;

public class LockedChamber : Chamber
{
    public LockedChamber()
    {
        var port1 = new ConnectionPort();
        var port2 = new ConnectionPort();

        port1.InnerSide = new SealedNode();
        port2.InnerSide = new SealedNode();
        
        ConnectionPorts.Add(1, port1);
        ConnectionPorts.Add(2, port2);
    }
}