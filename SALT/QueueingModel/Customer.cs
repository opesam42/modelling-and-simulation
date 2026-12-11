using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QueueingModel
{
    public class Customer
    {
        private static int id = 0;

        public Customer(int id, double arrival)
        {
            ID = id;
            ArrivalTime = arrival;
        }

        public double ArrivalTime { get; }

        public static int Count => id;

        public int ID { get; }

        public static int NextId => id++;
    }
}
