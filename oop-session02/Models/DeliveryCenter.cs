namespace oop_session02.Models;

#region 3. DeliveryCenter Class
public class DeliveryCenter
{
    #region Members
    private const int MaxShipments = 20;

    private readonly Shipment?[] _shipments = new Shipment?[MaxShipments];

    public string CenterName { get; set; }

    public DeliveryCenter() : this("Unnamed Center")
    {
    }

    public DeliveryCenter(string centerName)
    {
        CenterName = centerName;
    }
    #endregion

    #region Indexers (kept from Assignment 01)
    public Shipment? this[int index]
    {
        get => IsValidIndex(index) ? _shipments[index] : null;
        set
        {
            if (IsValidIndex(index))
                _shipments[index] = value;
        }
    }

    public Shipment? this[string trackingCode]
    {
        get
        {
            int index = FindIndex(trackingCode);
            return index >= 0 ? _shipments[index] : null;
        }
    }
    #endregion

    #region AddShipment() (kept from Assignment 01)

    public bool AddShipment(Shipment shipment)
    {
        if (shipment is null)
            return false;

        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] is null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }
    #endregion

    #region RemoveShipment()
    public bool RemoveShipment(string trackingCode)
    {
        int index = FindIndex(trackingCode);

        if (index < 0)
            return false;

        _shipments[index] = null;
        return true;
    }
    #endregion

    #region PrintAllShipments()

    public void PrintAllShipments()
    {
        bool isFirst = true;

        for (int i = 0; i < MaxShipments; i++)
        {
            Shipment? shipment = this[i];

            if (shipment is null)
                continue;

            if (!isFirst)
            {
                Console.WriteLine();
                Console.WriteLine(new string('-', 40));
                Console.WriteLine();
            }

            shipment.PrintShipment();
            isFirst = false;
        }

        if (isFirst)
            Console.WriteLine("There are no shipments in this delivery center.");
    }
    #endregion

    #region Private Helpers
    private bool IsValidIndex(int index) => index >= 0 && index < _shipments.Length;

    private int FindIndex(string trackingCode)
    {
        for (int i = 0; i < _shipments.Length; i++)
        {
            Shipment? shipment = _shipments[i];

            if (shipment is not null &&
                string.Equals(shipment.TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }
    #endregion
}
#endregion
