class ExpRNG
{  
    private double mean;
    private Random rng = new Random();
    public ExpRNG(double mean)
    {
        this.mean = mean;
    }

    public double Next()
    {
        // inverse transform: X = -mean * ln(U), U ~ Uniform(0,1)
        return -mean * Math.Log(1.0 - rng.NextDouble());
    }
}