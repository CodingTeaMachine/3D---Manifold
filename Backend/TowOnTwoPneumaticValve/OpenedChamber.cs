using Backend.Parts;

namespace Backend.TowOnTwoPneumaticValve;

public class OpenedChamber : Chamber
{
    public OpenedChamber()
    {
        var port1 = new ConnectionPort();
        var port2 = new ConnectionPort();

        port1.InnerSide = port2.InnerSide;
        port2.InnerSide = port1.InnerSide;
        
        ConnectionPorts.Add(1, port1);
        ConnectionPorts.Add(2, port2);
    }
}