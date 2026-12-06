using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PartialClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // partial class
            MyClass obj = new MyClass();
            obj.Method1();
            obj.Method2();

            // partial method with patial class
            MethodPartial_Person person = new MethodPartial_Person();
            person.BirthDay();
        }
    }
}
