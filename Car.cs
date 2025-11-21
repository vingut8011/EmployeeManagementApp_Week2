/************************************************************
Name: Vincent Y. Gutierrez
Date: 11/21/2025
Assignment: Week 2 – Interface Performance Assessment
Purpose: Car class implementing IVehicle interface.
************************************************************/

public class Car : IVehicle
{
    private string m_make;
    private string m_model;
    private bool m_running;
    private string m_destination;

    public Car(string make, string model)
    {
        m_make = make;
        m_model = model;
        m_running = false;
        m_destination = "N/A";
    }

    public string GetMake() => m_make;
    public string GetModel() => m_model;

    public void Start()
    {
        m_running = true;
    }

    public void Stop()
    {
        m_running = false;
    }

    public void Drive(string destination)
    {
        m_destination = destination;
    }

    public override string ToString()
    {
        string runStatus = m_running ? "running" : "not running";
        return $"Make: {m_make}\nModel: {m_model}\nThe car is {runStatus} and heading to {m_destination}.";
    }
}

