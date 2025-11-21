/************************************************************
 * Name: Vincent Y. Gutierrez
 * Date: 11/22/2025
 * Assignment: Week 3 – Abstraction, Constructors, Access Specifiers
 * Purpose: Concrete Car class that derives from VehicleBase
 *          and demonstrates constructor overloading and
 *          overriding abstract methods.
 ************************************************************/

using System;

namespace EmployeeManagementApp.Week3
{
    public class Car : VehicleBase
    {
        // Public read-only property – exposed safely through a getter
        public int PassengerCount { get; private set; }

        // Constructor 1 – no initial destination
        public Car(string make, string model, int passengerCount)
            : base(make, model)
        {
            PassengerCount = passengerCount;
        }

        // Constructor 2 – includes starting destination
        public Car(string make, string model, int passengerCount, string destination)
            : base(make, model, destination)
        {
            PassengerCount = passengerCount;
        }

        // Overrides of abstract methods from VehicleBase
        public override void Start()
        {
            m_running = true;
            Console.WriteLine($"Car {m_make} {m_model} is starting.");
        }

        public override void Stop()
        {
            m_running = false;
            Console.WriteLine($"Car {m_make} {m_model} is stopping.");
        }

        public override void Drive(string destination)
        {
            m_destination = destination;
            Console.WriteLine($"Car {m_make} {m_model} is driving to {destination}.");
        }

        // Adds extra information to the base ToString output
        public override string ToString()
        {
            string baseInfo = base.ToString();
            return baseInfo + $"\nPassengers: {PassengerCount}";
        }
    }
}



