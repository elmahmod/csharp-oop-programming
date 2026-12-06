using System;

namespace SealedClassAndMethod
{
    // Prevents inheritance from this class.
    public sealed class MySealedClass
    {
    }

    //public class MyTest : MySealedClass { } cannot inheritance from MySealedClass{}

    public class A
    {
        public virtual void Print()
        {
            Console.WriteLine("Print from A");
        }
    }

    public class B : A
    {
        // Prevents further overriding.
        public sealed override void Print()
        {
            Console.WriteLine("Print from B");
        }
    }

    public class C : B
    {
        // Inherits Print() but cannot override it.
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            A obj1 = new A();
            B obj2 = new B();
            C obj3 = new C();

            obj1.Print();
            obj2.Print();
            obj3.Print();

            Console.ReadKey();
        }
    }
}