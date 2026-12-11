public class Clock
{
    private double now;
    private double prev = 0;    // prev is used in the statistic part (avg no in queue and server utilisatin) 
    public Clock()
    {
        now = 0.0;
    } 

    public void Next(double time)
    {
        prev = now;
        now = time;
    }  

    public double Now()
    {
        return now;
    }

    public double Prev()
    {
        return prev;
    }
}