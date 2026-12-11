using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimLib
{
    public class Clock
    {
        private double now;
        private double prv = 0.0;

        public Clock()
        {
            now = 0.0;
        }

        public void Next(double time)
        {
            prv = now;
            now = time;
        }

        public double Now => now;

        public double Prv => prv;
    }
}
