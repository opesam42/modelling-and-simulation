using System;

class Program
{
    static void Main(string[] args)
    {
        QueueSystem simulation = new(100);
        Console.WriteLine( simulation.Start() );
    }
}