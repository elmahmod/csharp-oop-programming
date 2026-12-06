# 🔐 Internal Access Modifier in C#

> **Same assembly, shared access. Different assembly, restricted access.**

## 1. What is `internal`?

The `internal` access modifier makes a type or member accessible within the same assembly by default.

It is useful for hiding implementation details while allowing other classes in the library to use them.

## 2. A Simple Example

**Project: MyFirstLibraryClass**

`clsMyMath.cs`

```csharp
namespace MyFirstLibraryClass
{
    internal class clsMyMath
    {
        public int Sum(int x, int y)
        {
            return x + y;
        }
    }
}
```

`Calculator.cs`

```csharp
namespace MyFirstLibraryClass
{
    public class Calculator
    {
        public int Calculate()
        {
            clsMyMath math = new clsMyMath();
            return math.Sum(10, 20);
        }
    }
}
```

`Calculator` can access `clsMyMath` because both belong to the same assembly.

**Project: TestLibraryClass** (with a reference to the library)

```csharp
using MyFirstLibraryClass;

// clsMyMath math = new clsMyMath(); // Not accessible directly.

Calculator calc = new Calculator();
Console.WriteLine(calc.Calculate()); // 30
```

The external application uses the public API without accessing its internal implementation directly.

## 3. Visualize the Boundary

```mermaid
flowchart TD
    A[External Application] -->|Allowed| B
    subgraph Library[MyFirstLibraryClass.dll]
        B[public Calculator] -->|Allowed| C[internal clsMyMath]
    end
    A -. Direct access denied .-> C
```

## 4. Where Can We Access It?

| Location | `public` | `internal` | `private` |
|---|:---:|:---:|:---:|
| Inside the declaring class | ✅ | ✅ | ✅ |
| Another unrelated class in the same assembly | ✅ | ✅ | ❌ |
| Another assembly in the same solution | ✅ | ❌ | ❌ |
| Another assembly in a different solution | ✅ | ❌ | ❌ |

*Assumes accessible containing types, necessary references, and no special access grants.*

## 5. Solution vs. Assembly

| Concept | Purpose |
|---|---|
| Solution | Organizes projects. |
| Project | Organizes source files and build settings. |
| Assembly | The compiled .NET unit, commonly a DLL or EXE. |
| Namespace | Organizes type names. |
| Reference | Allows a project to use accessible types from another assembly. |

> **Same Solution ≠ Same Assembly**

A project reference or a DLL reference added through **Browse** does not bypass access modifiers. Two projects in one solution normally produce separate assemblies.

## 6. Why Use `internal`?

- Keep helper classes and implementation details inside a library.
- Expose only the public API that other projects need.
- Allow internal classes to cooperate without making everything public.

## 7. Golden Rules 🧠

- `internal` means assembly-level access.
- Access does not depend on the file, namespace, or solution.
- Top-level classes and interfaces are `internal` by default.
- A `public` member inside an `internal` class does not make that class publicly accessible.
- Adding a reference does not override access restrictions.
- `InternalsVisibleTo` can explicitly grant another assembly access to internal members.

---

**Remember:** A reference connects assemblies. An access modifier controls what you can access.
