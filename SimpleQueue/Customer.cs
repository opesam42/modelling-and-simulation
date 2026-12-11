using System.Collections;

class Customer
{
    private static int nextId = 0;
    private int id = nextId++;
    private double arrival_time;

    public Customer(double arrival_time)
    {
        this.arrival_time = arrival_time;
    }

    public double getArrivalTime()
    {
        return arrival_time;
    }

    public int getID()
    {
        return id;
    }

    // should they not be like departur time also 
}