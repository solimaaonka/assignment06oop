using assignment06;

internal class Program
{
    private static void Main(string[] args)
    {
        #region question01
        /* Struct is a value type so when the  variable is copied into another variable the copy is completely independent so modifying the copy does not affect the original */

        /* Class is a reference type so when the variable is copied into another variable both variables point to the same object in memory so modifying the object through one variable will be visible through the other */

        #endregion

        #region question02
        /*
        1- there is no validation
        2- all fields are public so they can change directly outside the class
        3- 
         */

        /*
         Making all fields private and exposing them through public properties we can validate it so we can reject negative numbers and empty descriptions
         */
        #endregion

        #region question03
        DeliveryCenter center = new DeliveryCenter();
        Shipment[] createdShipments = new Shipment[3];

        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"--- Enter Shipment {i} Data ---");

            Console.Write("TrackingCode: ");
            string trackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            Console.Write("Weight: ");
            double weight = Convert.ToDouble(Console.ReadLine());

            Console.Write("DeliveryFee: ");
            decimal deliveryFee = Convert.ToDecimal(Console.ReadLine());

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            Console.Write("Building Number: ");
            int buildingNumber = Convert.ToInt32(Console.ReadLine());

            DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
            Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, address);
            createdShipments[i - 1] = shipment;

            bool added = center.AddShipment(shipment);
            Console.WriteLine(added ? "Shipment added successfully." : "Delivery center is full.");
            Console.WriteLine();
        }

        Console.WriteLine("--- All Shipments ---");
        for (int i = 0; i < 3; i++)
        {
            Shipment s = center[i];
            if (s != null)
            {
                s.PrintShipment();
                Console.WriteLine();
            }
        }

        Console.Write("Enter a tracking code to search: ");
        string searchCode = Console.ReadLine();
        Shipment found = center[searchCode];

        if (found != null)
            Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
        else
            Console.WriteLine("Shipment not found.");

        Console.WriteLine();
        Console.WriteLine("--- Struct Copy Test ---");
        DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        DeliveryAddress copy = original; // value copy
        copy = new DeliveryAddress("Cairo", "Makram Ebeid Street", 20);

        Console.WriteLine($"Original Address: {original.GetFullAddress()}");
        Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");
        #endregion

        //السؤال التالت بصراحه خليت شات يساعدني ف الكود بس برضو مش ظابط 



    }
}