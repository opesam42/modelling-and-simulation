public enum ServerStatus{
    BUSY, IDLE
}

class QueueSystem : DES
{
    // Queue - this one stores their time of arrival
    private Queue<Customer> queue = new();
    private int num_delays_required;

    private ServerStatus status;

    int num_custs;
    double total_delay_time;

    private ExpRNG arrivalRng = new ExpRNG(1.0);
    private ExpRNG serviceRng = new ExpRNG(0.5);

    public QueueSystem(int num_delays_required)
    {
        this.num_delays_required = num_delays_required;
    }

    public override void EventHandler()
    {
        if(currEvent.getType() == EventType.Arrival)
        {
            Arrival();
        }
        else
        {
            Depart();
        }
    }

    public override void Init()
    {
        status = ServerStatus.IDLE;

        // set eventlist
        events.Add(
            new Event(EventType.Arrival, clock.Now() + arrivalRng.Next())
        );

        num_custs = 0;
        total_delay_time = 0.0;
    }

    
    void Arrival()
    {
        Customer customer = new Customer(clock.Now());
        
        if (status == ServerStatus.IDLE)
        {
            status = ServerStatus.BUSY;
            // overwrite the next departure time
            events.Add(new Event(EventType.Departure, clock.Now() + serviceRng.Next()));

            // this should only be updated when the system move from idle to busy
            total_delay_time += 0.0;
            num_custs ++;
        }
        else
        {
            // add customer to the queue
            queue.Enqueue(customer);
        }

        // update event list
        events.Add(
            new Event(EventType.Arrival, clock.Now() + arrivalRng.Next())
        );      
    }

    void Depart()
    {   
        if (queue.Count == 0)
        {
            status = ServerStatus.IDLE;
        }
        else
        {
            status = ServerStatus.BUSY;
            // remove from queue to enter service but before that take it arrival time for computing it delay time
            Customer customer = queue.Dequeue();
            double arrival_time = customer.getArrivalTime();
            double delay_time = clock.Now() - arrival_time;
            total_delay_time += delay_time;            
            num_custs ++;
            
            events.Add(
                new Event(EventType.Departure, clock.Now() + serviceRng.Next())
            );
        }      
    }
    protected override string GetReport()
    {
        double average_delay_time = total_delay_time/num_custs;
        return "Average Delay Time is " + average_delay_time;
    }

    protected override bool ShouldStop()
    {
        if (num_custs >= num_delays_required)
        {
            return true;    //stop
        }
        return false;   //continue
    }
    
}