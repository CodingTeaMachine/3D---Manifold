using Backend.Parts;

namespace Backend.ThreeOnTwoPneumaticValve;

public class StraightChamber : Chamber
{
    public StraightChamber()
    {
        var port1 = new ConnectionPort();
        var port2 = new ConnectionPort();
        var port3 = new ConnectionPort();

        port1.InnerSide = port2.InnerSide;
        port2.InnerSide = port1.InnerSide;
        
        port3.InnerSide = new SealedNode();
        
        ConnectionPorts.Add(1, port1);
        ConnectionPorts.Add(2, port2);
        ConnectionPorts.Add(3, port3);
    }
}