using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessTracker
{
    public class FitnessTracker
    {
        public string DeviceName { get; set; }
        public int BatteryLife { get; set; } = 24;
        public int TotalSteps { get; set; } = 0;
        public List<string> Users { get; set; } = new List<string>();
        public Activity CurrentActivity { get; set; }

        public FitnessTracker(string name)
        {
            DeviceName = name;
        }
        public virtual void TrackSteps(int steps)
        {
            if (steps < 1 || steps > 50000)
            {
                Console.WriteLine("enter a number of steps between 1 and 50,000.");
                return;
            }

            TotalSteps += steps;
            Console.WriteLine($"add {steps} steps. sum: {TotalSteps}.");
        }

        public virtual void AddUser(string name)
        {
            if (Users.Count >= 3)
            {
                Console.WriteLine("max 3 users.");
                return;
            }

            Users.Add(name);
            Console.WriteLine($"user {name} add.");
        }


        public void SetCurrentActivity(Activity activity)
        {
            CurrentActivity = activity;
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"{DeviceName}: battery = {BatteryLife} , steps = {TotalSteps}, users =  {Users.Count}.");
            if (CurrentActivity != null)
                Console.WriteLine($"activity: {CurrentActivity.ActivityName}");
        }
    }
    public class FitTrackPro : FitnessTracker
    {
        public int HeartRate { get; set; } = 70;
        public int SleepHours { get; set; } = 8;
        public FitTrackPro(string name) : base(name)
        {
        }
        public override void TrackSteps(int steps)
        {
            if (steps < 1 || steps > 100000)
            {
                Console.WriteLine("enter a number of steps between 1 and 100,000.");
                return;
            }
            TotalSteps += steps;
            Console.WriteLine($"add {steps} steps. sum: {TotalSteps}.");
        }
        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"heart rate = {HeartRate}, sleep hours = {SleepHours}.");
        }
    }
    public class Activity
    {
        public string ActivityName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public Activity(string name, DateTime start, DateTime end)
        {
            ActivityName = name;
            StartTime = start;
            EndTime = end;
        }
    }
}





