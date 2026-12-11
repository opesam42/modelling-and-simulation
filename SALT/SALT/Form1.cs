using SimLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Test_ClockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            double mean = 0.75;
            RNG rng = new SimLib.RNGs.ExpRNG(mean); //

            Clock clock = new Clock();

            string log = "";

            // uniform time distribution
            double tIn; // time interval

            for (int i = 0; i < 10; i++)
            {
                log += "\ntime[" + i + "]: " + clock.Now; // test initial time
                tIn = rng.Next(); // interarrival time
                clock.Next(clock.Now + tIn);
            }

            richTextBox.Text = log;
        }

        private void Test_ExponentialRNGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string log = "\n\n\tTest Exponential RNG with mean 0.5";

            double mean = 0.5;

            SimLib.RNG rng = SimLib.LIB.GetExponentialRNG(mean);

            for (int i = 0;i < 100;i++)
                log += "\n\t" + rng.Next();

            richTextBox.Text = log;
        }

        private void Test_SSQSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            double meanInterArrival = 5.0; // 5 mins interarrival customer

            double meanSerivce = 6.0; // 10 mins to service a customer
            
            int nofCust = 20; // number of customers to consider

            double limOnServiceTime = 100;

            QueueingModel.SSQS ssqs = new QueueingModel.SSQS("@EndOfServedCustomers", meanInterArrival, meanSerivce, nofCust, limOnServiceTime);

            richTextBox.Text = ssqs.Start();
        }
    }
}
