using OOP_Session02.smart_delivery;

namespace OOP_Session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 1
            /*
             *  a) What is the difference between a class and a struct?
             *      - struct                     - class
             *      - Value Type                 - Reference Type
             *      - implement interfaces       - support inhertance and implement interfaces
             *      - can't be null (unless ?)   - can be null
             *      - copy value                 - copy reference
             *      - small and simple data      - complex data with behavior
             *      
             *   b) Why are classes more suitable than structs for large applications?
             *      - Support for Inheritance and Polymorphism such Large applications rely on inheritance to reuse code
             *      - Better Memory and Performance with Large Data: Because classes are reference types, passing them to methods
             */
            #endregion
            #region question 2
            /*
             *  a) Which class is the parent class?
             *         -> Shipment
             *  b) Which class is the child class?
             *         -> ExpressShipment
             *  c) What members are inherited by ExpressShipment?
             *         -> inhert property (public string TrackingCode { get; set; })
             *  d) Why is inheritance better than duplicating the same code in multiple classes?
             *         ->Code Reusability
             *         ->Easier Maintenance
             *         ->Fewer Bugs & Consistency  
             */

            #endregion
            #region question 3
            Console.WriteLine("Enter Delivery Center Name:");
            string? centerName = Console.ReadLine();
            DeliveryCenter center = new DeliveryCenter(centerName);
            Console.WriteLine("\n--- Enter Standard Shipment Details ---");
            Console.Write("Tracking Code: ");
            string? code1 = Console.ReadLine();
            Console.Write("Description: ");
            string? desc1 = Console.ReadLine();
            Console.Write("Weight: ");
            decimal weight1 = decimal.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: ");
            decimal fee1 = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string? city1 = Console.ReadLine();
            Console.Write("Street: ");
            string? street1 = Console.ReadLine();

            DeliveryAddress addr1 = new DeliveryAddress(city1, street1,21);
            StandardShipment s1 = new StandardShipment(code1, desc1, weight1, fee1, addr1);
            center.AddShipment(s1);
            Console.WriteLine("\n--- Enter Express Shipment Details ---");
            Console.Write("Tracking Code: ");
            string? code2 = Console.ReadLine();
            Console.Write("Description: ");
            string? desc2 = Console.ReadLine();
            Console.Write("Weight: ");
            decimal weight2 = decimal.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: ");
            decimal fee2 = decimal.Parse(Console.ReadLine());
            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string city2 = Console.ReadLine();
            Console.Write("Street: ");
            string street2 = Console.ReadLine();

            DeliveryAddress addr2 = new DeliveryAddress(city2, street2 ,27);
            ExpressShipment s2 = new ExpressShipment(code2, desc2, weight2, fee2, addr2, extraFee);
            center.AddShipment(s2);

            Console.WriteLine("\n--- Enter International Shipment Details ---");
            Console.Write("Tracking Code: ");
            string code3 = Console.ReadLine();
            Console.Write("Description: ");
            string desc3 = Console.ReadLine();
            Console.Write("Weight: ");
            decimal weight3 = decimal.Parse(Console.ReadLine()!);
            Console.Write("Delivery Fee: ");
            decimal fee3 = decimal.Parse(Console.ReadLine());
            Console.Write("Destination Country: ");
            string country = Console.ReadLine();
            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string city3 = Console.ReadLine();
            Console.Write("Street: ");
            string street3 = Console.ReadLine();

            DeliveryAddress addr3 = new DeliveryAddress(city3, street3,30);
            InternationalShipment s3 = new InternationalShipment(code3, desc3, weight3, fee3, addr3, country, customsFee);
            center.AddShipment(s3);

            Console.WriteLine();
            center.PrintAllShipments();
            Console.WriteLine("\nEnter Tracking Code to Remove:");
            string removeCode = Console.ReadLine();

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            Console.WriteLine("\nRemaining Shipments:");
            center.PrintAllShipments();
            #endregion
        }
    }
}
