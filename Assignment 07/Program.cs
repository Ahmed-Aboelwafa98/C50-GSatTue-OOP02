using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment_07
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 01
            //a) What is the difference between a class and a struct?
            //ansower: A class is a reference type, while a struct is a value type.and the class save data in heap memory and struct save data in stack memory.
            //b) Why are classes more suitable than structs for large applications?
            //ansower :becouse class is a refrance type that it have more propertis suth as inheritance, polymorphism, and encapsulation that make code more easy and mor redable . 
            #endregion
            #region Question 02
            //a) Which class is the parent class?
            //ansower: The parent is shipment class.

            //b) Which class is the child class?
            //ansower: The child class is ExpressShipment class.

            //c) What members are inherited by ExpressShipment?
            //ansower:trackingCode.

            //d) Why is inheritance better than duplicating the same code in multiple classes?
            //ansower: Inheritance macke code more redable and easy to maintain and easy to run and doesn't need to write the same code in multiple classes.


            #endregion
            #region Question03Part02
            //2. Create Three Shipment Types
            //StandardShipment
            //ExpressShipment
            //InternationalShipment
            #endregion
            #region Question04&05
            DeliveryAddress destination = new DeliveryAddress();
            Console.Write("Enter youre Center Name: ");
            string centerName = Console.ReadLine();
            Console.WriteLine("###########################################################");
            Console.Write("Enter youre Destination City: ");
            destination.City = Console.ReadLine();
            Console.WriteLine("###########################################################");
            Console.Write("Enter youre Street: ");
            destination.Street = Console.ReadLine();
            Console.WriteLine("###########################################################");
            Console.Write("Enter youre Building Number: ");
            destination.BuildingNumber = int.TryParse(Console.ReadLine(), out int buildingNumber) ? buildingNumber : 0;
            Console.WriteLine("###########################################################");
            Console.Write("Enter youre Tracking Code: ");
            string trackingCode = Console.ReadLine();
            Console.WriteLine("###########################################################");
            Console.Write("Enter youre Weight by Kg: ");
            decimal weight =decimal.TryParse(Console.ReadLine(), out weight) ? weight : 0;
            Console.WriteLine("###########################################################");
            Console.Write("Enter youre Delivery Fee: ");
            decimal deliveryFee = decimal.TryParse(Console.ReadLine(), out deliveryFee) ? deliveryFee : 0;
            Console.WriteLine("###########################################################");
            Console.Write("Enter youre Description: ");
            string description = Console.ReadLine();
            Console.WriteLine("###########################################################");
            StandardShipment standardShipment = new StandardShipment(trackingCode, description, weight, deliveryFee, destination);
            standardShipment.PrintShipment();
            Console.WriteLine("###########################################################");
            Console.WriteLine("###########################################################");
            Console.WriteLine("###########################################################");
            Console.WriteLine("###########################################################");
            Console.Write("Enter Extra Fee: ");
            decimal extraFee = decimal.TryParse(Console.ReadLine(), out extraFee) ? extraFee : 0;
            Console.WriteLine("###########################################################");
            ExpressShipment expressShipment = new ExpressShipment(trackingCode, description, weight, deliveryFee, destination, extraFee);
            expressShipment.PrintShipment();
            Console.WriteLine("###########################################################");
            Console.WriteLine("###########################################################");
            Console.WriteLine("###########################################################");
            Console.WriteLine("###########################################################");

            Console.Write("Enter Customs Fee: ");
            decimal customsFee = decimal.TryParse(Console.ReadLine(), out customsFee) ? customsFee : 0;
            Console.WriteLine("##########################################################");
            Console.Write("Enter Destination Country: ");
            string destinationCountry = Console.ReadLine();

            InternationalShipment internationalShipment = new InternationalShipment(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee);
            Console.WriteLine($"Your Data is :\n {internationalShipment}");

            Console.WriteLine("###########################################################");
            Console.WriteLine("###########################################################");
            Console.WriteLine("###########################################################");
            Console.WriteLine("###########################################################");
            DeliveryCenter center = new DeliveryCenter();
            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);

            center.PrintAllShipments();

            Console.Write("Enter tracking code to search: ");
            Shipment found = center[Console.ReadLine()];
            if (found != null)
                found.PrintShipment();
            else
                Console.WriteLine("Shipment not found.");

            Console.Write("Enter tracking code to remove: ");
            center.PrintAllShipments();
            #endregion
        }
    }
}
