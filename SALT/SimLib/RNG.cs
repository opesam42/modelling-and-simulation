using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimLib
{
    public abstract class RNG
    {
        public RNG()
        {

        }

        public abstract double Next();
    }
}
