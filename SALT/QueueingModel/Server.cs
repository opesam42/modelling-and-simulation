using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QueueingModel
{
    public enum Status
    {
        Idle = 0,
        Busy = 1
    }

    public class Server
    {
        private static int id = 0;

        public Server(int id)
        {
            ID = id;
        }

        public static int Count => id;

        public Customer Customer { get; set; }

        public int ID { get; }

        public static int NextId => id++;

        public Status Status => (Customer == null) ? Status.Idle : Status.Busy;
    }
}
