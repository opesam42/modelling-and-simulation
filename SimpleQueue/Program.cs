using System;

class Program
{
    static void Main(string[] args)
    {
        QueueSystem simulation = new();
        simulation.RunSimulation(100);
    }
}