/************************************************************
Name: Vincent Y. Gutierrez
Date: 11/21/2025
Assignment: Week 2 – Interface Performance Assessment
Purpose: Main class demonstrating interfaces & polymorphism.
************************************************************/

using System;
using System.Collections.Generic;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("------------------------------------------------");
        Console.WriteLine("Vincent Y. Gutierrez – Week 2 Interface Performance Assessment");
        Console.WriteLine("------------------------------------------------\n");

        // Create Car objects
        Car car1 = new Car("Ford", "Festiva");
        Car car2 = new Car("Honda", "Accord");

        // Create CargoTruck objects
        CargoTruck truck1 = new CargoTruck("Volvo", "VNL 860", "150 cubic ft");
        CargoTruck truck2 = new CargoTruck("Ford", "Transit", "123 cubic ft");

        // Start/Stop & Drive actions
        car1.Start();
        car1.Drive("Miami, FL");

        car2.Stop();
        car2.Drive("Atlanta, GA");

        truck1.Stop();
        truck1.Drive("Richmond, VA");

        truck2.Start();
        truck2.Drive("Virginia Beach, VA");

        // List<IVehicle>
        List<IVehicle> vehicles = new List<IVehicle>();
        vehicles.Add(car1);
        vehicles.Add(car2);
        vehicles.Add(truck1);
        vehicles.Add(truck2);

        // Print from List
        Console.WriteLine("Vehicles printed from List\n");
        foreach (IVehicle v in vehicles)
        {
            PrintVehicle(v);
            Console.WriteLine();
        }

        // Print individually
        Console.WriteLine("Vehicles printed directly\n");
        PrintVehicle(car1);
        Console.WriteLine();
        PrintVehicle(car2);
        Console.WriteLine();
        PrintVehicle(truck1);
        Console.WriteLine();
        PrintVehicle(truck2);

        Console.WriteLine("\nEnd of Week 2 Program.");
    }

    // Print Method
    private static void PrintVehicle(IVehicle v)
    {
        Console.WriteLine(v.ToString());
    }
}

