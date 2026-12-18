using System.Diagnostics;
using OOP_4;
using static System.Runtime.InteropServices.JavaScript.JSType;

Console.WriteLine("El Gazar speak OOP...");

#region Theoretical Questions

//Q1 Abstraction
//a) What is Abstraction in Object-Oriented Programming?
// Abstraction means hiding the implementation details and showing only the essential features to the user.

//b) Why is abstraction considered one of the four pillars of OOP?
// Because it reduces complexity (the user deals with a simple view only), allows changing the implementation
// and supports polymorphism and loose coupling

//Q2 Abstract Classes vs. Interfaces
//a) What is the difference between an Abstract Class and an Interface?
// Abstract Class:
//   - Can have abstract methods (no body) AND normal methods with implementation.
//   - Can have fields, constructors, and access modifiers.
//   - A class can inherit from only ONE abstract class.
// Interface:
//   - Defines a contract only (methods/properties signatures).
//   - A class can implement MANY interfaces.


//b) When would you choose an Interface instead of an Abstract Class?
// - When unrelated classes need to share the same behavior (capability).
// - When a class needs to implement more than one contract

//c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
// - abstract classes:  does not support multiple class inheritance, a class can inherit from only one class 
// - interfaces: Yes. A class can implement as many interfaces as needed
#endregion

#region  Practical
//8 Main() Checklist
DeliveryCenter center = new DeliveryCenter();
Console.Write("Enter the delivery center name: ");
center.CenterName = Console.ReadLine();
//☐ a. Create one StandardShipment.
Console.WriteLine("\n--- Standard Shipment ---");
Console.Write("Tracking Code (e.g. SH001): ");
string code1 = Console.ReadLine();
Console.Write("Description: ");
string desc1 = Console.ReadLine();

double weight1;
Console.Write("Weight (kg): ");
while (!double.TryParse(Console.ReadLine(), out weight1) || weight1 <= 0)
{
    Console.Write("Invalid weight. Enter a number greater than 0: ");
}

decimal fee1;
Console.Write("Delivery Fee (EGP): ");
while (!decimal.TryParse(Console.ReadLine(), out fee1) || fee1 <= 0)
{
    Console.Write("Invalid fee. Enter a number greater than 0: ");
}

Console.Write("City: ");
string city1 = Console.ReadLine();
Console.Write("Street: ");
string street1 = Console.ReadLine();

int building1;
Console.Write("Building Number: ");
while (!int.TryParse(Console.ReadLine(), out building1) || building1 <= 0)
{
    Console.Write("Invalid number. Enter a whole number greater than 0: ");
}

StandardShipment standard = new StandardShipment(code1, desc1, weight1, fee1,
    new DeliveryAddress(city1, street1, building1));

//☐ b. Create one ExpressShipment.
Console.WriteLine("\n--- Express Shipment ---");
Console.Write("Tracking Code (e.g. SH002): ");
string code2 = Console.ReadLine();
Console.Write("Description: ");
string desc2 = Console.ReadLine();

double weight2;
Console.Write("Weight (kg): ");
while (!double.TryParse(Console.ReadLine(), out weight2) || weight2 <= 0)
{
    Console.Write("Invalid weight. Enter a number greater than 0: ");
}

decimal fee2;
Console.Write("Delivery Fee (EGP): ");
while (!decimal.TryParse(Console.ReadLine(), out fee2) || fee2 <= 0)
{
    Console.Write("Invalid fee. Enter a number greater than 0: ");
}

Console.Write("City: ");
string city2 = Console.ReadLine();
Console.Write("Street: ");
string street2 = Console.ReadLine();

int building2;
Console.Write("Building Number: ");
while (!int.TryParse(Console.ReadLine(), out building2) || building2 <= 0)
{
    Console.Write("Invalid number. Enter a whole number greater than 0: ");
}

decimal extraFee;
Console.Write("Extra Fee (EGP): ");
while (!decimal.TryParse(Console.ReadLine(), out extraFee) || extraFee <= 0)
{
    Console.Write("Invalid extra fee. Enter a number greater than 0: ");
}

ExpressShipment express = new ExpressShipment(code2, desc2, weight2, fee2,
    new DeliveryAddress(city2, street2, building2), extraFee);

//☐ c. Create one InternationalShipment.
Console.WriteLine("\n--- International Shipment ---");
Console.Write("Tracking Code (e.g. SH003): ");
string code3 = Console.ReadLine();
Console.Write("Description: ");
string desc3 = Console.ReadLine();

double weight3;
Console.Write("Weight (kg): ");
while (!double.TryParse(Console.ReadLine(), out weight3) || weight3 <= 0)
{
    Console.Write("Invalid weight. Enter a number greater than 0: ");
}

decimal fee3;
Console.Write("Delivery Fee (EGP): ");
while (!decimal.TryParse(Console.ReadLine(), out fee3) || fee3 <= 0)
{
    Console.Write("Invalid fee. Enter a number greater than 0: ");
}

Console.Write("City: ");
string city3 = Console.ReadLine();
Console.Write("Street: ");
string street3 = Console.ReadLine();

int building3;
Console.Write("Building Number: ");
while (!int.TryParse(Console.ReadLine(), out building3) || building3 <= 0)
{
    Console.Write("Invalid number. Enter a whole number greater than 0: ");
}

Console.Write("Destination Country: ");
string country = Console.ReadLine();

decimal customsFee;
Console.Write("Customs Fee (EGP): ");
while (!decimal.TryParse(Console.ReadLine(), out customsFee) || customsFee <= 0)
{
    Console.Write("Invalid customs fee. Enter a number greater than 0: ");
}

InternationalShipment international = new InternationalShipment(code3, desc3, weight3, fee3,
    new DeliveryAddress(city3, street3, building3), country, customsFee);

//☐ d. Add all shipments to the DeliveryCenter.
center.AddShipment(standard);
center.AddShipment(express);
center.AddShipment(international);

//☐ e. Print all shipment details.
Console.WriteLine(center.CenterName);
Console.WriteLine("---------------------------------");
center.PrintAllShipments();
//☐ f. Print the tracking status of every shipment.
Console.WriteLine("Tracking Status");
Console.WriteLine("==========================================");
center.PrintTrackingStatuses();

//☐ g. Print the insurance cost of every shipment.
Console.WriteLine("Insurance");
Console.WriteLine("==========================================");
DeliveryReport report = new DeliveryReport();
Console.WriteLine("standard shipment ...");
report.PrintInsurance(standard);

Console.WriteLine("Express shipment ...");
report.PrintInsurance(express);

Console.WriteLine("international shipment ...");
report.PrintInsurance(international);

//☐ h. Store the shipment objects in an ITrackable[] array and print their tracking statuses.
ITrackable[] trackables = { standard, express, international };
Console.WriteLine("----------------------------------");
foreach(ITrackable i in trackables)
{
    report.PrintShipment(i);
}

//☐ i. Store the shipment objects in an IInsurable[] array and print their insurance values.
Console.WriteLine("---------------------------------");
IInsurable[] insurables = { standard, express, international };
foreach (IInsurable i in insurables)
{
    Console.WriteLine($"{i.CalculateInsurance()} EGP");
}

Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
#endregion