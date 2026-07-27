using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_5
{
    public class Car : IMovable
    {
        private bool started = false;
        public void Start()
        {
            Console.WriteLine("Car started.");
            started = true;
        }
        public void Stop()
        {
            Console.WriteLine("Car stopped.");
            started = false;
        }
        public bool Started
        {
            get { return started; }
        }
        public void TurnLeft()
        {
            Console.WriteLine("Car turned left.");
        }
        public void TurnRight()
        {
            Console.WriteLine("Car turned right.");
        }
        public void Accelerate()
        {
            Console.WriteLine("Car is accelerating.");
        }
        public void Brake()
        {
            Console.WriteLine("Car is braking.");
        }
    }
}
