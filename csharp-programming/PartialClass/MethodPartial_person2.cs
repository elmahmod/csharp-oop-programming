using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PartialClass
{
    internal partial class MethodPartial_Person
    {
        partial void PrintAge() // Implementation
        {
            Console.WriteLine("Current Age {0}", Age);
        }
    }
}
