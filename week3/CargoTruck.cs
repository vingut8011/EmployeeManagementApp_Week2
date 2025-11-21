/************************************************************
 * Name: Vincent Y. Gutierrez
 * Date: 11/22/2025
 * Assignment: Week 3 – Abstraction, Constructors, Access Specifiers
 * Purpose: Concrete CargoTruck class that derives from
 *          VehicleBase and demonstrates abstraction and
 *          access specifiers.
 ************************************************************/

using System;

namespace EmployeeManagementApp.Week3
{
    public class CargoTruck : VehicleBase
    {
        // Public read-only property – safe external access
        public double CargoCapacity { get; private set; } // e.g., cubic feet

        // Constructor 1 – basic truck info
        public CargoTruck(string make, string model, double cargoCapacity)
            : base(make, model)
        {
            CargoCapacity = cargoCapacity;
        }

        // Constructor 2 – includes starting destination
        public CargoTruck(string make, string model, double cargoCapacity, string destination)
            : base(make, model, destination)
        {
            CargoCapacity = cargoCapacity;
        }

        public override void Start()
        {
            m_running = true;
            Console.WriteLine($"Truck {m_make} {m_model} is starting.");
        }

        public override void Stop()
        {
            m_running = false;
            Console.WriteLine($"Truck {m_make} {m_model} is stopping.");
        }

        public override void Drive(string destination)
        {
            m_destination = destination;
            Console.WriteLine(
                $"Truck {m_make} {m_model} is hauling cargo to {destination}.");
        }

        public override string ToString()
        {
            string baseInfo = base.ToString();
            return baseInfo + $"\nCargo Capacity: {CargoCapacity} cubic ft";
        }
    }
}



