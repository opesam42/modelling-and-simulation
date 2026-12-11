using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QueueingModel
{
    public class Queue
    {
        private List<Customer> customers;

        private static int id = 0;

        public Queue(int id)
        {
            customers = new List<Customer>();

            ID = id;
        }

        public static int Count => id;

        public void AddCustomer(Customer customer) => customers.Add(customer);

        public Customer GetCustomer()
        {
            if (customers.Count == 0)
                return null;
            Customer c = customers[0];
            customers.RemoveAt(0);
            return c;
        }

        public int ID { get; }

        public bool IsEmpty => customers.Count == 0 ? true : false;

        public int Length => customers.Count;

        public static int NextId => id++;
        
    }
}
