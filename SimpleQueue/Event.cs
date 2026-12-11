public enum EventType{Arrival, Departure}

class Event
{
    // shared across all object
    private static int nextId = 0;
    private EventType type;
    private double time;
    private int id;

    public Event(EventType type, double time)
    {
        this.type = type;
        this.time = time;
        
        id = nextId++;
    }
    
    public double getTime()
    {
        return time;
    }

    public EventType getType()
    {
        return type;
    }

    public int getID()
    {
        return id;
    }



}