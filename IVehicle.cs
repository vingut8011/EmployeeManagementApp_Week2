/************************************************************
Name: Vincent Y. Gutierrez
Date: 11/21/2025
Assignment: Week 2 – Interface Performance Assessment
Purpose: Defines the IVehicle interface and required behaviors.
************************************************************/

public interface IVehicle
{
    string GetMake();
    string GetModel();
    void Start();
    void Stop();
    void Drive(string destination);
}

