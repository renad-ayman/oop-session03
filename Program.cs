// Part 01: Theoretical Questions

// Q1 Overloading, Overriding, and Binding
// a) What is the difference between Method Overloading and Method Overriding?
// Answer: Method Overloading allows multiple methods with the same name but different parameters within the same class. Method Overriding allows a child class to provide a specific implementation of a method that is already defined in its parent class.

// b) What is the difference between Static Binding and Dynamic Binding?
// Answer: Static Binding occurs at compile-time, where the method to be called is determined based on the reference type. Dynamic Binding occurs at runtime, where the method to be called is determined based on the actual object type.

// Q2 Sealed Classes and Methods
// a) What is the purpose of the sealed keyword when applied to a class?
// Answer: The sealed keyword prevents a class from being inherited, ensuring that no other class can derive from it.

// b) What is the difference between a sealed class and a sealed method?
// Answer: A sealed class cannot be inherited, while a sealed method cannot be overridden in derived classes.

// c) Can a sealed method be overridden? Why?
// Answer: No, a sealed method cannot be overridden because the sealed keyword prevents further overriding in derived classes.

// Part 02: Practical Questions
// Question 1

using System;

namespace OOP_3rd_Assignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // Question 10 (a)
            Driver driver = new Driver(
                1,
                "Ahmed Mohamed",
                "01012345678"
            );

            // Question 10 (b)
            DeliveryCenter center = new DeliveryCenter("Delivery Center");

            // Question 10 (c)
            center.CenterDriver = driver;

            // Question 10 (d)
            StandardShipment standard = new StandardShipment(
                "SH001",
                "Laptop",
                3,
                80,
                new DeliveryAddress("Cairo", "Tahrir Street", 15)
            );

            // Question 10 (e)
            ExpressShipment express = new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2,
                60,
                new DeliveryAddress("Cairo", "Nasr Street", 20),
                30
            );

            // Question 10 (f)
            InternationalShipment international = new InternationalShipment(
                "SH003",
                "Television",
                8,
                120,
                new DeliveryAddress("Cairo", "Main Street", 30),
                "Germany",
                100
            );

            // Question 10 (g)
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // Question 10 (h)
            center.PrintAllShipments();

            // Question 10 (i)
            Console.WriteLine("\nPrinting Using DeliveryHelper...");

            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("Standard Shipment Printed Successfully.");

            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("Express Shipment Printed Successfully.");

            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("International Shipment Printed Successfully.");

            // Question 10 (j)
            Console.WriteLine("\nUpdating Weight...");

            Console.WriteLine("Original Weight: " + standard.Weight + " KG");

            standard.UpdateWeight(5);

            Console.WriteLine("Updated Weight: " + standard.Weight + " KG");

            standard.UpdateWeight(5, 0.5m);

            Console.WriteLine("Updated Weight After Packing: " +
                standard.Weight + " KG");

            // Question 10 (k)
            Console.WriteLine("\nPrinting Using Shipment[]...");

            Shipment[] mixedShipments =
            {
                standard,
                express,
                international
            };

            foreach (Shipment shipment in mixedShipments)
            {
                shipment.PrintShipment();
            }

            // Question 10 (l)
            CompletedShipment completed = new CompletedShipment(
                "SH004",
                "Book",
                1,
                20,
                new DeliveryAddress("Cairo", "Main Street", 10)
            );

            completed.PrintShipment();

            PriorityInternationalShipment priority =
                new PriorityInternationalShipment(
                    "SH005",
                    "Camera",
                    2,
                    100,
                    new DeliveryAddress("Cairo", "Main Street", 5),
                    "France",
                    50
                );

            priority.GenerateCustomsReport();

            Console.ReadKey();
        }
    }
}