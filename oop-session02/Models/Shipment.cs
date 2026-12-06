namespace oop_session02.Models;

#region 1. Shipment Class
public class Shipment
{
    #region Private Fields
    // The default values are valid, so an object never holds invalid data.
    private string _trackingCode = "Unknown";
    private string _description = "Unknown";
    private decimal _weight = 1;
    private decimal _deliveryFee = 50;
    #endregion

    #region Properties (with validation)
    // Rule for every setter: an invalid value is ignored, so the previous valid value is kept.

    // Read-only from outside the class (private setter).
    public string TrackingCode
    {
        get => _trackingCode;
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _trackingCode = value;
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }

    public decimal Weight
    {
        get => _weight;
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    // Public getter, private setter: the fee changes only through UpdateDeliveryFee().
    public decimal DeliveryFee
    {
        get => _deliveryFee;
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }
    #endregion

    #region EstimatedCost
    // Calculated when requested (never stored in a field).
    // virtual: the child classes override it to add their own fee.
    public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5);
    #endregion

    #region Constructor Overloading
    // 1st constructor: only the tracking code, everything else gets a default value.
    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    // 2nd constructor: all the data. The setters ignore invalid values,
    // so the object always ends up with valid data.
    public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }
    #endregion

    #region UpdateDeliveryFee()
    // Updates the fee only when the new fee is greater than 0.
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }
    #endregion

    #region PrintShipment()
    // Prints the common data, then the child's extra data, then the estimated cost.
    // The child classes only override the small methods below (they never repeat this code).
    public void PrintShipment()
    {
        Console.WriteLine(GetTitle());
        Console.WriteLine();
        PrintField("Tracking Code", TrackingCode);
        PrintField("Description", Description);
        PrintField("Weight", $"{Weight} KG");
        PrintField("Delivery Fee", $"{DeliveryFee} EGP");
        PrintField("Destination", Destination.GetFullAddress());
        PrintExtraDetails();
        PrintField("Estimated Cost", $"{EstimatedCost} EGP");
    }

    protected virtual string GetTitle() => "Shipment";

    protected virtual int GetLabelWidth() => 14;

    // Child classes print their own extra lines here.
    protected virtual void PrintExtraDetails()
    {
    }

    protected void PrintField(string label, object value)
    {
        Console.WriteLine($"{label.PadRight(GetLabelWidth())}: {value}");
    }
    #endregion
}
#endregion
