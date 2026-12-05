using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    // Defines the basic contract for a person.
    public interface IPerson
    {
        string FirstName { get; set; }
        string LastName { get; set; }

        void Introduce();
        void Print();
    }

    // Defines communication capabilities.
    public interface ICommunicate
    {
        void CallPhone();
        void SendEmail(string title, string body);
        void SendSMS(string title, string body);
        void SendFax(string title, string body);
    }

    // Implements both interfaces and provides shared behavior.
    public abstract class Person : IPerson, ICommunicate
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Leaves the implementation to derived classes.
        public abstract void Introduce();

        // Additional method outside the interface contracts.
        public void GoodBye()
        {
            Console.WriteLine("Bye");
        }

        public void Print()
        {
            Console.WriteLine("i am print method");
        }

        public void CallPhone()
        {

        }

        public void SendEmail(string title, string body)
        {
            Console.WriteLine("i am send email method");
        }

        public void SendFax(string title, string body)
        {
            Console.WriteLine("i am send send fax method");
        }

        public void SendSMS(string title, string body)
        {
            Console.WriteLine("i am send send send sms method");
        }
    }

    // Inherits the shared implementation from Person.
    public class Employee : Person
    {
        public override void Introduce()
        {
            Console.WriteLine($"Hi, I am {FirstName} {LastName}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // An interface cannot be instantiated directly.
            // IPerson Person1 = new IPerson();

            VehiclesSystem.Run();
        }
    }
}