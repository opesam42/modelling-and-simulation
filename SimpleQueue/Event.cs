public enum EventType{Arrival, Departure}

class Event
{
    // shared across all object
    private static int nextId = 0;
    private EventType type;
    private double time;
    private int id;
    private int? serverId;

    public Event(EventType type, double time, int? serverId=null)
    {
        this.type = type;
        this.time = time;
        this.serverId = serverId;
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

    public int? getServerId()
    {
        return serverId;
    }



}