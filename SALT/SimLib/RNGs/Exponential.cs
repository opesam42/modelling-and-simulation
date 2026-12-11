using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimLib;

namespace SimLib.RNGs
{
    /// <summary>
    /// Exponential Random Number Generator
    /// </summary>
    public class ExpRNG : RNG
    {
        private System.Random random = new System.Random();

        private double mean;

        public ExpRNG(double mean)
            : base()
        {
            this.mean = mean;
        }

        public double Mean => mean;

        public override double Next() => (0.0 - mean) * System.Math.Log(random.NextDouble());
    }
}
