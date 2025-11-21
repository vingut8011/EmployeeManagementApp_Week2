/************************************************************
 * Name: Vincent Y. Gutierrez
 * Date: 11/22/2025
 * Assignment: Week 3 – Abstraction, Constructors, Access Specifiers
 * Purpose: Defines the IVehicle interface and required behaviors.
 ************************************************************/

using System;

namespace EmployeeManagementApp.Week3
{
    // Interface used as a contract for all vehicle types.
    public interface IVehicle
    {
        string GetMake();
        string GetModel();
        void Start();
        void Stop();
        void Drive(string destination);
    }
}


