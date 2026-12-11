using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimLib
{
    public abstract class DES
    {
        private Clock clock;

        private Event currEvent;

        private List<Event> events = new List<Event>();

        private State state;

        public DES()
        {

        }

        public Clock Clock => clock;

        public Event CurrEvent => currEvent;

        public List<Event> Events => events;

        protected abstract string GetReport();

        /// <summary>
        /// initialization routine
        /// </summary>
        public virtual void Init()
        {
            // set the simulation clock
            clock = new Clock();
        }

        public abstract void EventHandler();

        public abstract void GatherContinuousStatistics(double timeInterval, params double[] data);

        public abstract void GatherDiscreteStatistics(params double[] data);

        public abstract int Next();

        public string Start()
        {
            // invoke initialization routing: setup global variable
            Init();

            //
            while (Next() == 1) ;
            
            // generate report
            return GetReport();
        }

        public State State => state;

        protected void Timing()
        {
            if (Events.Count == 0)
                throw new Exception();

            // sort event by increasing time
            IOrderedEnumerable<Event> o = Events.OrderBy(e => e.Time);

            // select most recent event
            currEvent = o.ElementAt(0);

            // advance simulated time
            Clock.Next(currEvent.Time);

            // remove event from event list
            Events.Remove(currEvent);
        }
    }
}
