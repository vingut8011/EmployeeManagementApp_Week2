/************************************************************
 * Name: Vincent Y. Gutierrez
 * Date: 11/22/2025
 * Assignment: Week 3 – Abstraction, Constructors, Access Specifiers
 * Purpose: Abstract base class for the vehicle hierarchy.
 *          Demonstrates abstraction, constructors, and
 *          access specifiers.
 ************************************************************/

using System;

namespace EmployeeManagementApp.Week3
{
    // Abstract base class: provides shared state and behavior.
    // Implements IVehicle, but leaves some behavior abstract.
    public abstract class VehicleBase : IVehicle
    {
        // PROTECTED FIELDS (visible only to this class + derived classes)
        protected string m_make;
        protected string m_model;
        protected bool m_running;
        protected string m_destination;

        // Constructor 1 – basic make/model
        protected VehicleBase(string make, string model)
        {
            m_make = make;
            m_model = model;
            m_running = false;
            m_destination = "N/A";
        }

        // Constructor 2 – make/model with starting destination
        protected VehicleBase(string make, string model, string destination)
        {
            m_make = make;
            m_model = model;
            m_running = false;
            m_destination = destination;
        }

        // PUBLIC methods that satisfy the IVehicle contract
        public string GetMake() => m_make;
        public string GetModel() => m_model;

        // ABSTRACT methods must be implemented in derived classes
        public abstract void Start();
        public abstract void Stop();
        public abstract void Drive(string destination);

        // Common ToString for all vehicles
        public override string ToString()
        {
            string runningText = m_running ? "running" : "not running";
            return $"Make: {m_make}\n" +
                   $"Model: {m_model}\n" +
                   $"Status: The vehicle is {runningText} and heading to {m_destination}.";
        }
    }
}



