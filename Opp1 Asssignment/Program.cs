namespace Opp1_Asssignment;

public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber} {Street}, {City}";
    }
}

internal class Program
{
    static void Main(string[] args)
    {
        DeliveryCenter center = new DeliveryCenter(10);

        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"Enter Shipment {i} Data");

            Console.Write("Tracking Code: ");
            string code = Console.ReadLine();

            Console.Write("Description: ");
            string desc = Console.ReadLine();

            Console.Write("Weight: ");
            double weight = double.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal fee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            Console.Write("Building Number: ");
            int building = int.Parse(Console.ReadLine());

            DeliveryAddress address = new DeliveryAddress(city, street, building);
            Shipment shipment = new Shipment(code, desc, weight, fee, address);

            if (center.AddShipment(shipment))
                Console.WriteLine("Shipment added successfully.\n");
            else
                Console.WriteLine("Delivery center is full.\n");
        }

        Console.WriteLine("--- All Shipments ---");
        for (int i = 0; i < center.Count; i++)
        {
            center[i].PrintShipment();
            Console.WriteLine();
        }

      
        Console.Write("Enter a tracking code to search: ");
        string searchCode = Console.ReadLine();

        Shipment found = center[searchCode];
        if (found.TrackingCode != null)
            Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
        else
            Console.WriteLine("Shipment not found");

    
        Console.WriteLine("\n--- Struct Copy Test ---");
        DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        DeliveryAddress copy = original;
        copy.BuildingNumber = 20;
        copy.Street = "Makram Ebeid Street";

        Console.WriteLine($"Original Address: {original.GetFullAddress()}");
        Console.WriteLine($"Copied Address:   {copy.GetFullAddress()}");
    }
}