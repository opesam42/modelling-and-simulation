using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimLib
{
    public class Event
    {
        private static int ID = 0;

        private int eventID;

        public string eventType; // AARIVAL or DEPARTURE

        public Event(string eventType, int eventID, double time)
        {
            this.eventType = eventType;
            this.eventID = eventID;

            Time = time;
        }

        public int EventID => eventID;

        public string EventType => eventType;

        public static int NextID() => ID++;

        public double Time { get; }
    }
}
