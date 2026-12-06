namespace oop_session02.Models;

#region 2. Shipment Types : InternationalShipment
public class InternationalShipment : Shipment
{
    private string _destinationCountry = "Unknown";
    private decimal _customsFee;

    public string DestinationCountry
    {
        get => _destinationCountry;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get => _customsFee;
        set
        {
            if (value >= 0)
                _customsFee = value;
        }
    }

    public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,
                                 string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

    protected override string GetTitle() => "International Shipment";

    protected override int GetLabelWidth() => 20;

    protected override void PrintExtraDetails()
    {
        PrintField("Destination Country", DestinationCountry);
        PrintField("Customs Fee", $"{CustomsFee} EGP");
    }
}
#endregion
