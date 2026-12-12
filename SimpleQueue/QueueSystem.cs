using System.Net;

public enum ServerStatus{
    BUSY, IDLE
}

class QueueSystem : DES
{
    // Queue - this one stores their time of arrival
    private Queue<Customer> queue = new();
    private int num_delays_required;

    // private Server server = new();
    private List<Server> servers = new(); 

    int num_custs;
    double total_delay_time;
    int num_of_servers;

    private ExpRNG arrivalRng = new ExpRNG(1.0);
    private ExpRNG serviceRng = new ExpRNG(0.5);

    private double area_num_in_queue;
    private double area_server_status;

    public QueueSystem(int num_delays_required, int num_of_servers)
    {
        this.num_delays_required = num_delays_required;

        if (num_of_servers <= 0)
        {
            throw new Exception("Number of servers should be grater than 0");
        }
        for(int i = 0; i < num_of_servers; i++)
        {
            servers.Add(new Server());
        }
        this.num_of_servers = num_of_servers;

        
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

        Server? idleServer = null;
        // check for idle servers
        foreach(Server s in servers)
        {
            if (s.getStatus() == ServerStatus.IDLE)
            {
                idleServer = s;
                break;
            }
        }

        if (idleServer != null)
        {
            idleServer.setCustomer(customer);
            // overwrite the next departure time
            events.Add(new Event(
                type: EventType.Departure, 
                time: clock.Now() + serviceRng.Next(),
                serverId: idleServer.getID()
                )
            );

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
        // find which server just finshed
        Server? server = null;
        foreach(Server s in servers)
        {
            if( s.getID() == currEvent.getServerId())
            {
                server = s;
                break;
            }
        }

        if (server == null)
        {
            throw new Exception("Departure event has no matching server");
        }

        if (queue.Count == 0)
        {
            // server becoms idle
            server.setCustomer(null);
        }
        else
        {
            // remove from queue to enter service but before that take it arrival time for computing it delay time
            Customer customer = queue.Dequeue();
            server.setCustomer(customer);

            double arrival_time = customer.getArrivalTime();
            double delay_time = clock.Now() - arrival_time;
            total_delay_time += delay_time;            
            num_custs ++;
            
            // set the departure event of the task been served
            events.Add(
                new Event(
                    type: EventType.Departure, 
                    time: clock.Now() + serviceRng.Next(),
                    serverId: server.getID()
                )
            );
        }      
    }

    protected override void UpdateStats()
    {
        double dt = clock.Now() - clock.Prev();
        area_num_in_queue += queue.Count * dt;

        int busy_servers = 0;
        foreach(Server s in servers)
        {
            if(s.getStatus() == ServerStatus.BUSY)
            {
                busy_servers++;
            }
        }
        
        area_server_status += busy_servers * dt;
    }

    protected override string GetReport()
    {
        double average_delay_time = total_delay_time/num_custs;
        double average_num_in_queue = area_num_in_queue/clock.Now();
        double server_utilzation = area_server_status/(clock.Now() * servers.Count);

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