/************************************************************
 * Name: Vincent Y. Gutierrez
 * Date: 11/22/2025
 * Assignment: Week 3 – Abstraction, Constructors, Access Specifiers
 * Purpose: Main application class. Demonstrates an abstract
 *          base class, constructor overloading, access
 *          specifiers, and polymorphism using IVehicle.
 ************************************************************/

using System;
using System.Collections.Generic;

namespace EmployeeManagementApp.Week3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Informative indicator for the assignment
            Console.WriteLine("************************************************************");
            Console.WriteLine("Vincent Y. Gutierrez - Week 3 Abstraction, Constructors,");
            Console.WriteLine("and Access Specifiers Performance Assessment");
            Console.WriteLine("************************************************************");
            Console.WriteLine();

            // Simple welcome / instructions
            Console.WriteLine("Welcome to the Vehicle Management Demo (Week 3).");
            Console.WriteLine("This program creates Car and CargoTruck objects,");
            Console.WriteLine("starts them, sends them to destinations, and then stops them.");
            Console.WriteLine();

            // List of IVehicle demonstrates polymorphism using the interface
            List<IVehicle> vehicles = new List<IVehicle>();

            // Instantiate classes with realistic information (uses constructors)
            Car commuterCar = new Car("Honda", "Civic", 5, "San Antonio, TX");
            CargoTruck deliveryTruck = new CargoTruck("Volvo", "VNL 860", 150.0, "Dallas, TX");

            vehicles.Add(commuterCar);
            vehicles.Add(deliveryTruck);

            Console.WriteLine("=== Starting all vehicles (abstract method overrides) ===\n");
            foreach (IVehicle vehicle in vehicles)
            {
                vehicle.Start();
            }

            Console.WriteLine("\n=== Driving vehicles to updated destinations ===\n");
            commuterCar.Drive("Austin, TX");
            deliveryTruck.Drive("Houston, TX");

            Console.WriteLine("\n=== Vehicle details (ToString + abstraction) ===\n");
            Console.WriteLine("Car object:");
            Console.WriteLine(commuterCar);
            Console.WriteLine();
            Console.WriteLine("CargoTruck object:");
            Console.WriteLine(deliveryTruck);

            Console.WriteLine("\n=== Stopping all vehicles ===\n");
            foreach (IVehicle vehicle in vehicles)
            {
                vehicle.Stop();
            }

            Console.WriteLine("\nEnd of Week 3 demo. Press any key to close.");
            Console.ReadKey();
        }
    }
}


