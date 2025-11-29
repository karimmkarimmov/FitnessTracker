namespace FitnessTracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                
                FitnessTracker basicTracker = new FitnessTracker("John's Tracker");


                basicTracker.AddUser("John");
                basicTracker.TrackSteps(10000);
                basicTracker.PrintInfo();
            }
        }
    }
}
