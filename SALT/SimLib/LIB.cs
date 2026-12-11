using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimLib
{
    public class LIB
    {
        public static RNG GetExponentialRNG(double mean) => new RNGs.ExpRNG(mean);
    }
}