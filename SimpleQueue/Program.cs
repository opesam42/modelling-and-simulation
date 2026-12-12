using System;

class Program
{
    static void Main(string[] args)
    {
        QueueSystem simulation = new(1000, 5);
        Console.WriteLine( simulation.Start() );
    }
}