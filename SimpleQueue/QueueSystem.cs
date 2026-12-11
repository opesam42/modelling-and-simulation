using EventList = (double next_arrival_time, double next_departure_time);

public enum ServerStatus{
    BUSY, IDLE
}
public enum EventType{Arrival, Departure, None}

class QueueSystem
{
    const int Q_LIMIT = 100;
    // private double sim_time;
    private Clock clock = new();

    // Queue - this one stores their time of arrival
    private Queue<double> queue = new();

    private ServerStatus status;
    private EventType next_event;   

    // private float last_event_time;
    public EventList eventList =
    (
        next_arrival_time: double.PositiveInfinity,
        next_departure_time: double.PositiveInfinity
    );
    int num_custs;
    double total_delay_time;

    // library variables
    // Fixed input data from Law Section 1.4.2
    static double[] interarrivals = { 0.4, 1.2, 0.5, 1.7, 0.2, 1.6 };
    static double[] service_times = { 2.0, 0.7, 0.2, 1.1, 3.7, 0.6 };

    static int arrival_idx = 0;
    static int service_idx = 0;

    void Initialize()
    {
        status = ServerStatus.IDLE;

        // set eventlist
        eventList.next_arrival_time = clock.Now() + interarrivals[arrival_idx];
        arrival_idx ++;

        // eventList.next_arrival_time = sim_time +    
        num_custs = 0;
        total_delay_time = 0.0;
    }

    void Timing()
    /* Change simulation time and also determine the next event type */
    {
        double next_event_time;
        next_event = EventType.None;
        
        if (eventList.next_arrival_time <= eventList.next_departure_time)
        {
            next_event_time = eventList.next_arrival_time;
            next_event = EventType.Arrival;
        }
        else
        {
            next_event_time = eventList.next_departure_time;
            next_event = EventType.Departure;
        }

        if (next_event == EventType.None)
        {
            Environment.Exit(1);
        }

        // update simulation time
        clock.Next(next_event_time);
    }

    void Arrival()
    {
        if (status == ServerStatus.IDLE)
        {
            status = ServerStatus.BUSY;
            // overwrite the next departure time
            eventList.next_departure_time = clock.Now() + service_times[service_idx];
            service_idx ++;

            // this should only be updated when the system move from idle to busy
            total_delay_time += 0.0;
            num_custs ++;
        }
        else
        {
            queue.Enqueue(clock.Now());
        }

        // update event list
        if (arrival_idx < interarrivals.Length)
        // if it is not the last customer
        {
            eventList.next_arrival_time = clock.Now() + interarrivals[arrival_idx];
            arrival_idx ++;
        }
        else
        {
            eventList.next_arrival_time = double.PositiveInfinity;
        }
        
        
    }

    void Depart()
    {   
        if (queue.Count == 0)
        {
            status = ServerStatus.IDLE;
            eventList.next_departure_time = double.PositiveInfinity;
        }
        else
        {
            status = ServerStatus.BUSY;
            // remove from queue to enter service but before that take it arrival time for computing it delay time
            double arrival_time = queue.Dequeue();
            double delay_time = clock.Now() - arrival_time;
            total_delay_time += delay_time;            
            num_custs ++;
            
            eventList.next_departure_time = clock.Now() + service_times[service_idx];
            service_idx ++;
        }      
    }
    void Report()
        {
            double average_delay_time = total_delay_time/num_custs;
            Console.WriteLine("Average Delay Time is " + average_delay_time);
        }
    
    public void RunSimulation()
    {      
        Initialize();

        int num_delays_required = interarrivals.Length;

        // while (queue.Count() < Q_LIMIT)
        while(num_custs < num_delays_required)
        {
            Timing();
            
            if (next_event == EventType.Arrival)
            {
                Arrival();
            }
            else if (next_event == EventType.Departure)
            {
                Depart();
            }
            else
            {
                Environment.Exit(1);
            }
        }
        Report();
    }

}