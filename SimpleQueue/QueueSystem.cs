using System.Net;

public enum ServerStatus{
    BUSY, IDLE
}

class QueueSystem : DES
{
    // Queue - this one stores their time of arrival
    private Queue<Customer> queue = new();
    private int num_delays_required;

    private Server server = new();

    int num_custs;
    double total_delay_time;

    private ExpRNG arrivalRng = new ExpRNG(1.0);
    private ExpRNG serviceRng = new ExpRNG(0.5);

    private double area_num_in_queue;
    private double area_server_status;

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

        if (server.getStatus() == ServerStatus.IDLE)
        {
            server.setCustomer(customer);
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
            // server becoms idle
            server.setCustomer(null);
        }
        else
        {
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

    protected override void UpdateStats()
    {
        double dt = clock.Now() - clock.Prev();
        area_num_in_queue += queue.Count * dt;

        // 1 -> BUSY, 0 -> IDLE
        int status_int = 0;

        if(server.getStatus() == ServerStatus.BUSY)
        {
            status_int = 1;
        }
        
        area_server_status += status_int * dt;
    }

    protected override string GetReport()
    {
        double average_delay_time = total_delay_time/num_custs;
        double average_num_in_queue = area_num_in_queue/clock.Now();
        double server_utilzation = area_server_status/clock.Now();

        return "Average delay in queue:   " + average_delay_time
         + "\nAverage number in queue:  " + average_num_in_queue
         + "\nServer utilisation:       " + (server_utilzation * 100) + "%"
         + "\nSimulation ended at time: " + clock.Now();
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