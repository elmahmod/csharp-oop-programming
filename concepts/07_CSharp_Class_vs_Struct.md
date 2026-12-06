# Class vs. Struct in C#

> **Class copies the reference. Struct copies the value.**

Both `class` and `struct` allow us to create custom types with fields, properties, methods, and constructors. Their main difference is how their values behave when assigned or copied.

## 1. Class — Reference Type

A class variable holds a reference to an object. Assigning it to another variable copies the reference, not the object.

```csharp
public class Person
{
    public int Age;
}
```

```csharp
Person p1 = new Person();
p1.Age = 20;

Person p2 = p1;
p2.Age = 30;

Console.WriteLine(p1.Age); // 30
Console.WriteLine(p2.Age); // 30
```

```mermaid
flowchart LR
    p1[p1] --> obj[Person: Age = 30]
    p2[p2] --> obj
```

**Two references, one object.** Both variables refer to the same person.

## 2. Struct — Value Type

A struct variable contains a value. Assigning it to another variable copies that value.

```csharp
public struct Point
{
    public int X;
}
```

```csharp
Point p1 = new Point();
p1.X = 20;

Point p2 = p1;
p2.X = 30;

Console.WriteLine(p1.X); // 20
Console.WriteLine(p2.X); // 30
```

```mermaid
flowchart LR
    p1[p1] --> v1[X = 20]
    p2[p2] --> v2[X = 30]
```

**Two independent values.** Changing one copy's integer field does not affect the other.

> A struct copy is shallow: if a struct contains reference-type fields, the references are copied, not the objects they point to.

## 3. Quick Comparison

| Feature | Class | Struct |
|---|---|---|
| Type | Reference type | Value type |
| Assignment | Copies the reference | Copies the value |
| Class inheritance | Supported | Not supported |
| Interface implementation | Yes | Yes |
| Fields, properties, methods | Yes | Yes |
| Constructors | Yes | Yes |
| Abstract | Supported | Not supported |
| Inheritable | Unless sealed | No |
| Null | Can be null | Only with `Nullable<T>` / `T?` |

## 4. Stack vs. Heap

Class objects are typically allocated on the managed heap. Struct values are stored according to their context: they may be local values, fields inside objects, array elements, or boxed objects on the heap.

**Do not memorize “class = heap, struct = stack.”** The important distinction is reference semantics vs. value semantics.

## 5. When Should You Use Each?

| Use a Class | Use a Struct |
|---|---|
| Objects with identity | Small, self-contained values |
| Shared mutable state | Value-copy semantics |
| Inheritance is needed | Preferably immutable data |
| `Person`, `Employee`, `Car` | `Point`, `Color`, `DateTime`, `TimeSpan` |

## Golden Rules

- Use `class` by default for objects with identity and behavior.
- Use `struct` when value semantics are appropriate.
- Prefer immutable structs.
- Both can implement interfaces, but structs cannot inherit from another class or struct.
- Choosing a struct does not automatically make code faster.

> **Class represents an object with identity; Struct represents a value.**
