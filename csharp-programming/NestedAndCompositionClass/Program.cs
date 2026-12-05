using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NestedAndCompositionClass
{
    public class Car
    {
        public string Brand { get; set; }

        // Nested Class
        private class Engine
        {
            public void Start()
            {
                Console.WriteLine("Engine started.");
            }

            public void Stop()
            {
                Console.WriteLine("Engine stopped.");
            }
        }

        // Composition: Car owns an Engine object.
        private readonly Engine _engine = new Engine();

        public void StartCar()
        {
            _engine.Start();
            Console.WriteLine($"{Brand} started.");
        }

        public void StopCar()
        {
            _engine.Stop();
            Console.WriteLine($"{Brand} stopped.");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car();

            car.Brand = "BMW";

            car.StartCar();
            car.StopCar();

            Console.ReadKey();
        }
    }
}