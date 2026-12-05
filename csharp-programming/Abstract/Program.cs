using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract
{
    public abstract class Person // cannot create object 
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public abstract void Introduce(); // abstract method    
        public void GoodBye()
        {
            Console.WriteLine("Bye");
        }
    }
    public class Employee : Person
    {
        public int EmployeeId { get; set; }
        public override void Introduce() // use override
        {
            Console.WriteLine($"Hi, my name is {FirstName} {LastName} and my Id {EmployeeId}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //Person person = new Person(); Wrong!

            Employee emp = new Employee();

            emp.EmployeeId = 1;
            emp.FirstName = "ased";
            emp.LastName = "loae";

            emp.Introduce();
            emp.GoodBye();
        }
    }
}
