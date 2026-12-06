
using System.Globalization;
using oop_session02.Models;

namespace oop_session02;

#region Part 01 : Theoretical Questions

#region Question 1
// a) What is the difference between a class and a struct?
//
//    Class  : a reference type. The variable holds a reference to an object that lives on the
//             heap, so copying the variable copies only the reference (both variables point to
//             the same object). It supports inheritance, it can be null, and the Garbage
//             Collector cleans it up.
//    Struct : a value type. The variable holds the data itself, so copying it creates an
//             independent copy. It cannot inherit from another type or be inherited (it can
//             only implement interfaces) and it is never null (unless it is Nullable<T>).
//
// b) Why are classes more suitable than structs for large applications?
//
//    - Inheritance and polymorphism: classes let us build hierarchies (Shipment ->
//      StandardShipment / ExpressShipment / InternationalShipment), reuse code and extend the
//      system without touching the old code.
//    - Reference semantics: a big object is passed by reference, not copied. A large struct is
//      copied on every assignment and method call, which costs performance and causes bugs
//      when a copy is changed by mistake.
//    - Identity and changing state: real entities (shipment, customer, delivery center) have an
//      identity and their data changes over time. Structs are meant for small, simple values
//      (like DeliveryAddress).
//    - Design support: abstract / virtual members, null for "no object", and most frameworks
//      (ASP.NET Core, Entity Framework, Dependency Injection) are built around classes.
#endregion

#region Question 2
// Code: Shipment { TrackingCode }  and  ExpressShipment : Shipment { ExtraFee }
//
// a) Which class is the parent class?
//    Shipment (the base class).
//
// b) Which class is the child class?
//    ExpressShipment (the derived class), because it is declared as "ExpressShipment : Shipment".
//
// c) What members are inherited by ExpressShipment?
//    It inherits TrackingCode from Shipment (plus the System.Object members such as ToString()
//    and Equals()). ExtraFee is NOT inherited, it is ExpressShipment's own property.
//    Constructors are never inherited, and private members of the parent exist inside the
//    object but the child cannot access them.
//
// d) Why is inheritance better than duplicating the same code in multiple classes?
//    - Reuse: the common members are written once in the parent and shared by all children.
//    - Easy maintenance: a fix or a change is made in one place, not in every class.
//    - Consistency: all the types behave the same way for the shared data.
//    - Polymorphism: every child can be treated as a Shipment (e.g. DeliveryCenter keeps
//      them all in one Shipment[] array).
//    - Extensibility: a new shipment type is just a new small child class.
#endregion

#endregion

internal class Program
{
    #region Part 02 : Practical

    // 1. Shipment Class, 2. Shipment Types (Standard / Express / International) and
    // 3. DeliveryCenter Class are in the Models folder.

    #region 4. Demonstrate Class Relationships
    // Inheritance (Is-A):
    //
    //   Shipment
    //   |-- StandardShipment
    //   |-- ExpressShipment
    //   '-- InternationalShipment
    //
    // Each child is declared as ": Shipment" and calls the base constructor (constructor
    // chaining). DeliveryCenter keeps all of them in one Shipment[] and calls
    // PrintShipment() / EstimatedCost, so the child's own version runs (polymorphism).
    //
    // Other relationships used in the project:
    // - Has-A (composition): Shipment has a DeliveryAddress (Destination).
    // - Has-Many (aggregation): DeliveryCenter has many Shipments.
    #endregion

    #region 5. In Main
    private static void Main()
    {



        DeliveryCenter center = new DeliveryCenter();


        center.CenterName = ReadText("Enter Delivery Center Name");
        Console.WriteLine();
        StandardShipment standard = ReadStandardShipment();

        Console.WriteLine();
        ExpressShipment express = ReadExpressShipment();

        Console.WriteLine();
        InternationalShipment international = ReadInternationalShipment();


        Console.WriteLine();
        AddToCenter(center, standard);
        AddToCenter(center, express);
        AddToCenter(center, international);

        PrintBanner($"Delivery Center : {center.CenterName}");
        center.PrintAllShipments();

        Console.WriteLine();
        string searchCode = ReadText("Enter Tracking Code to Search");
        Shipment? found = center[searchCode];

        if (found is null)
        {
            Console.WriteLine("Shipment not found.");
        }
        else
        {
            Console.WriteLine();
            found.PrintShipment();
        }

        Console.WriteLine();
        string removeCode = ReadText("Enter Tracking Code to Remove");

        Console.WriteLine(center.RemoveShipment(removeCode)
            ? "Shipment Removed Successfully."
            : "Shipment not found.");


        PrintBanner("Remaining Shipments");
        center.PrintAllShipments();
    }
    #endregion

    #region Helpers (reading data from the user)
    private static StandardShipment ReadStandardShipment()
    {
        Console.WriteLine("--- Enter Standard Shipment Data ---");
        var (code, description, weight, fee, destination) = ReadShipmentData();

        return new StandardShipment(code, description, weight, fee, destination);
    }

    private static ExpressShipment ReadExpressShipment()
    {
        Console.WriteLine("--- Enter Express Shipment Data ---");
        var (code, description, weight, fee, destination) = ReadShipmentData();
        decimal extraFee = ReadDecimal("Extra Fee (EGP)", allowZero: true);

        return new ExpressShipment(code, description, weight, fee, destination, extraFee);
    }

    private static InternationalShipment ReadInternationalShipment()
    {
        Console.WriteLine("--- Enter International Shipment Data ---");
        var (code, description, weight, fee, destination) = ReadShipmentData();
        string country = ReadText("Destination Country");
        decimal customsFee = ReadDecimal("Customs Fee (EGP)", allowZero: true);

        return new InternationalShipment(code, description, weight, fee, destination, country, customsFee);
    }

    private static (string Code, string Description, decimal Weight, decimal Fee, DeliveryAddress Destination) ReadShipmentData()
    {
        string code = ReadText("Tracking Code");
        string description = ReadText("Description");
        decimal weight = ReadDecimal("Weight (KG)");
        decimal fee = ReadDecimal("Delivery Fee (EGP)");

        string city = ReadText("City");
        string street = ReadText("Street");
        int buildingNumber = ReadInt("Building Number");

        return (code, description, weight, fee, new DeliveryAddress(city, street, buildingNumber));
    }

    private static void AddToCenter(DeliveryCenter center, Shipment shipment)
    {
        Console.WriteLine(center.AddShipment(shipment)
            ? "Shipment Added Successfully."
            : "The delivery center is full, the shipment was not added.");
    }

    private static void PrintBanner(string title)
    {
        string line = new string('=', 40);

        Console.WriteLine();
        Console.WriteLine(line);
        Console.WriteLine(title);
        Console.WriteLine(line);
    }

    private static string Prompt(string label)
    {
        Console.Write($"{label}: ");

        return Console.ReadLine()?.Trim()
               ?? throw new EndOfStreamException("The input stream was closed.");
    }
    private static string ReadText(string label)
    {
        while (true)
        {
            string input = Prompt(label);

            if (input.Length > 0)
                return input;

            Console.WriteLine("The value cannot be empty, try again.");
        }
    }

    private static decimal ReadDecimal(string label, bool allowZero = false)
    {
        while (true)
        {
            string input = Prompt(label);

            if (decimal.TryParse(input, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal value)
                && (allowZero ? value >= 0 : value > 0))
            {
                return value;
            }

            Console.WriteLine(allowZero
                ? "Please enter a number that is 0 or more."
                : "Please enter a number greater than 0.");
        }
    }

    private static int ReadInt(string label)
    {
        while (true)
        {
            string input = Prompt(label);

            if (int.TryParse(input, out int value) && value > 0)
                return value;

            Console.WriteLine("Please enter a whole number greater than 0.");
        }
    }
    #endregion

    #endregion
}
