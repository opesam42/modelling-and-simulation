abstract class DES
{
    protected Clock clock = new();
    protected List<Event> events = new();
    protected Event currEvent = null!;

    protected void Timing()
    /* Change simulation time and also determine the next event type */
    {
        if (events.Count == 0)
        {
            Environment.Exit(1);
        }

        // choose the next event (the one with the smallesnt time)
        Event next = events[0];
        foreach(Event e in events)
        {
            if(e.getTime() < next.getTime())
            {
                next = e;
            }
        }

        events.Remove(next);       
        // update simulation time
        clock.Next(next.getTime());

        currEvent = next;
    }

    public string Start()
    {
        Init();
        do
        {
            Timing();
            UpdateStats();
            EventHandler();
        } while(!ShouldStop());
        
        return GetReport();
    }

    public abstract void Init();
    public abstract void EventHandler();
    protected abstract bool ShouldStop();
    protected abstract string GetReport();
    protected abstract void UpdateStats();

    
}