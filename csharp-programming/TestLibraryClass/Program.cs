using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyFirstLibraryClass;

namespace TestLibraryClass
{
    // Get Math Library by using Reference in projects section!
    internal class Program
    {
        static void Main(string[] args)
        {
            clsMyMath math = new clsMyMath();
            Console.WriteLine(math.Sum(1, 2));
            Console.WriteLine(math.Sum(1, 2, 3));
        }
    }
}
