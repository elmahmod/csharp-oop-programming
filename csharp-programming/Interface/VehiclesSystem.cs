using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    public interface IDrivable
    {
        void Start();
        void Stop();
        void Drive();

    }
    public interface IMaintainable
    {
        void Repair();
        void Clean();
    }

    public abstract class Vehicle : IDrivable, IMaintainable
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public void Start()
        {
            Console.WriteLine("Vehicle started.");

        }
        public void Stop()
        {
            Console.WriteLine("Vehicle stopped.");
        }
        public abstract void Drive();
        public void Repair()
        {
            Console.WriteLine("Vehicle repaired.");

        }
        public void Clean()
        {
            Console.WriteLine("Vehicle cleaned.");
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Year: {Year}");
        }
    }

    public class Car : Vehicle
    {
        public int NumberOfDoors { get; set; }
        public override void Drive()
        {
            Console.WriteLine("Driving a car");
        }
    }
    public class Motorcycle : Vehicle
    {
        public bool HasSidecar { get; set; }
        public override void Drive()
        {
            Console.WriteLine("Driving a motorcycle");
        }
    }

    internal class VehiclesSystem
    {
        public static void Run()
        {
            Car bm = new Car();
            bm.Brand = "BMW";
            bm.Model = "x-15";
            bm.Year = 2025;
            bm.PrintInfo();
            Console.WriteLine();

            bm.Start();
            bm.Drive();
            bm.Stop();
            bm.Repair();
            bm.Clean();
            Console.WriteLine();

            Motorcycle mt = new Motorcycle();
            mt.Brand = "stoe";
            mt.Model = "ss-22";
            mt.Year = 2014;
            mt.PrintInfo();
            Console.WriteLine();

            mt.Start();
            mt.Drive();
            mt.Stop();
            mt.Repair();
            mt.Clean();
        }
    }
}
