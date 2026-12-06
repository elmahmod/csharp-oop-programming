using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PartialClass
{
    internal partial class MethodPartial_Person
    {
        public int Age { set; get; }
        partial void PrintAge(); // Optional partial method declaration.
        public void BirthDay()
        {
            Age++;
            PrintAge();
        }
    }
}

// Traditional Partial Method Rules:
// 1. Must be declared inside a partial class.
// 2. Must use the partial keyword in both declaration and implementation.
// 3. Must have a void return type.
// 4. Is implicitly private (no access modifier).
// 5. Cannot have out parameters.
// 6. Declaration and implementation must have matching signatures.
// 7. Implementation is optional.
// 8. If not implemented, the compiler removes the declaration and its calls.