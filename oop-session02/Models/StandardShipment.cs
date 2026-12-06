namespace oop_session02.Models;

#region 2. Shipment Types : StandardShipment
public class StandardShipment : Shipment
{

    public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    protected override string GetTitle() => "Standard Shipment";
}
#endregion
