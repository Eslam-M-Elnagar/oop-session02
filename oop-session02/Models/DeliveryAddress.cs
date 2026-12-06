namespace oop_session02.Models;

#region Before You Start : DeliveryAddress stays a struct

public struct DeliveryAddress
{
    public string City { get; set; }
    public string Street { get; set; }
    public int BuildingNumber { get; set; }

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }


    public string GetFullAddress() => $"{BuildingNumber} {Street}, {City}";
}
#endregion
