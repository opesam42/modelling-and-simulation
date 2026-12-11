using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

using SimLib;

namespace QueueingModel
{
    public class SSQS : DES
    {
        private string report = "";

        private Server server;
        private List<double> n_d; // number delayed
        private List<double> n_q; // area under number in queue
        private List<double> n_s; // area under server status

        private Queue queue;

        private State state;

        private RNG rngArrival;
        
        private RNG rngService;
        private int limitOnServedCust;
        private double limitOnPeriodOfService;
        private string terminationCond;
        private double meanInterArrival;
        private double meanService;

        public SSQS(string terminationCond, double meanInterArrival, double meanService, int limitOnServedCust, double limitOnPeriodOfService)
            : base()
        {
            rngArrival = LIB.GetExponentialRNG(meanInterArrival);

            rngService = LIB.GetExponentialRNG(meanService);

            n_d = new List<double>();
            n_s = new List<double>();
            n_q = new List<double>();
            
            state = new State(new string[] { "nofCust" });
            state["nofCust"] = 0;

            server = new Server(Server.NextId);

            this.terminationCond = terminationCond;
            this.limitOnPeriodOfService = limitOnPeriodOfService;
            this.limitOnServedCust = limitOnServedCust;
            this.meanInterArrival = meanInterArrival;
            this.meanService = meanService;

            queue = new Queue(Queue.NextId);
        }

        /// <summary>
        /// arrival routine
        /// </summary>
        private void ArrivalEventHandler()
        {
            // 0. create custosmer
            Customer customer = new Customer(Customer.NextId, Clock.Now);

            // 1. schedule the next arrival event
            double t = rngArrival.Next();
            Events.Add(new Event("Arrival", Event.NextID(), Clock.Now + t));

            // 2. select action based on server status
            switch (server.Status)
            {
                case Status.Busy:
                    // add customer to queue
                    queue.AddCustomer(customer);
                    // 
                    break;

                case Status.Idle:
                    // 0. set delay for this customer to zero and gather discrete
                    GatherDiscreteStatistics(0.0);
                    // 1. add one to the number of customers serviced
                    int n = (int)state["nofCust"];
                    n += 1;
                    state["nofCust"] = n;
                    // 2. make server busy by assigning customer
                    server.Customer = customer;
                    // 3. schedule a departure event for customer
                    t = rngService.Next();
                    Events.Add(new Event("Departure", Event.NextID(), Clock.Now + t));
                    break;
            }
        }

        /// <summary>
        /// departure routine
        /// </summary>
        private void DepartureEventHandler()
        {
            switch (queue.IsEmpty)
            {
                case false:
                    // remove customer from queue
                    Customer customer = queue.GetCustomer();
                    double t = Clock.Now - customer.ArrivalTime; // delay in queue
                    // gather statistics
                    GatherDiscreteStatistics(t);
                    // schedule departure event for customer
                    t = rngService.Next();
                    Events.Add(new Event("Departure", Event.NextID(), Clock.Now + t));
                    server.Customer = customer;
                    // 
                    break;
                case true:
                    // make the server idle
                    if (server.Status == Status.Idle)
                        throw new Exception();
                    server.Customer = null;
                    // eliminate departure event from consideration
                    // what to do?
                    break;
            }
        }

        public override void EventHandler()
        {
            Event e = CurrEvent;

            switch(e.EventType)
            {
                case "Arrival":
                    ArrivalEventHandler();
                    break;

                case "Departure":
                    DepartureEventHandler();
                    break;

            }
        }

        public override void GatherContinuousStatistics(double timeInterval, params double[] data)
        {
            n_s.Add(data[0] * timeInterval); // calculate area under server status
            n_q.Add(data[1] * timeInterval); // calculate area under number of customers in queue
        }

        public override void GatherDiscreteStatistics(params double[] data)
        {
            n_d.Add(data[0]);
        }

        protected override string GetReport()
        {
            report += "\n\tMean Interarrival Time: " + meanInterArrival;
            report += "\n\tMean Service Time: " + meanService;
            report += "\n\tTermination Condition: " + terminationCond;
            // report += ;
            report += "\n\tNumber of Customers Served: " + n_d.Count;
            report += "\n\tNumber of in Queue: " + queue.Length;

            // compute and extract statistics

            // 1. average delay in queue
            double x = 0.0;
            for (int i = 0; i < n_d.Count; i++)
                x += n_d[i];
            x /= n_d.Count;
            report += "\n\tAverage Delay in Queue: " + x;

            // 2. average number in queue
            x = 0.0;
            for (int i = 0; i < n_q.Count; i++)
                x += n_q[i];
            x /= Clock.Now;
            report += "\n\tAverage Number in Queue: " + x;

            // 3. server utilization
            x = 0.0;
            for (int i = 0; i < n_s.Count; i++)
                x += n_s[i];
            x /= Clock.Now;
            report += "\n\tServer Utilization(%) " + (x * 100);

            // 4. time service ended
            report += "\n\tTime Simulation Ended: " + Clock.Now;

            // return report
            return report;
            
        }

        public override void Init()
        {
            // set simulation clock to t = 0;
            base.Init();

            // initialize event list
            double t = rngArrival.Next();
            Event e = new Event("Arrival", Event.NextID(), Clock.Now + t);            
            Events.Add(e);

            // initialize system state and statistical counters
        }

        public override int Next()
        {

            Timing();

            // gather continousTimeStatistics
            double v = Clock.Now - Clock.Prv;
            GatherContinuousStatistics(v, (int)server.Status, queue.Length);

            // event routine
            EventHandler();

            // ckecks of end of simulation
            switch (terminationCond)
            {
                case "@EndOfServicePeriod":
                    if (Clock.Now >= limitOnPeriodOfService)
                        return 0;
                    break;
                case "@EndOfServedCustomers":
                    if (n_d.Count >= limitOnServedCust)
                        return 0;
                    break;
            }
            
            return 1;
        }
    }
}
