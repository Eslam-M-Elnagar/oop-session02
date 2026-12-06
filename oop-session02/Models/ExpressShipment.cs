namespace oop_session02.Models;

#region 2. Shipment Types : ExpressShipment
public class ExpressShipment : Shipment
{
    private decimal _extraFee;

    public decimal ExtraFee
    {
        get => _extraFee;
        set
        {
            if (value >= 0)
                _extraFee = value;
        }
    }

    public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;

    protected override string GetTitle() => "Express Shipment";

    protected override void PrintExtraDetails()
    {
        PrintField("Extra Fee", $"{ExtraFee} EGP");
    }
}
#endregion
