# The Four Pillars of Object-Oriented Programming (OOP)

Object-oriented programming is built on four fundamental principles that help us design organized, reusable, flexible, and maintainable software.

| Pillar | Core Idea |
| :--- | :--- |
| **Encapsulation** | Protect and control access to data. |
| **Abstraction** | Hide unnecessary complexity. |
| **Inheritance** | Reuse and extend existing code. |
| **Polymorphism** | Work with different types through a common contract. |

---

## 01 — Encapsulation

Encapsulation is the practice of grouping related data and behavior inside a class and controlling how that data can be accessed or modified.

**Purpose:** Protect the internal state of an object and prevent invalid changes.

**Common C# tools:** Access modifiers (`private`, `public`, `protected`) and properties.

> Protect the data and control how it is accessed.

## 02 — Abstraction

Abstraction is the practice of hiding unnecessary implementation details and exposing only the essential information and behavior.

It focuses on **what** an object does rather than **how** it does it internally.

**Purpose:** Reduce complexity and make objects easier to use.

**Common C# tools:** Interfaces, abstract classes, and well-defined public methods.

> Show what is necessary; hide unnecessary complexity.

## 03 — Inheritance

Inheritance allows a derived class to inherit accessible members and behavior from an existing base class, while adding or specializing its own behavior.

It represents an **IS-A** relationship.

**Purpose:** Reuse and extend existing code, reduce duplication, and establish relationships between types.

> Reuse what is common; extend what is different.

## 04 — Polymorphism

Polymorphism means **many forms**. It allows different types to be treated uniformly through a common type or contract while retaining their own behavior.

### Compile-Time Polymorphism (Static)

Commonly achieved through **method overloading**: multiple methods share the same name but differ in their parameter lists.

The compiler selects the appropriate overload based on the arguments and their compile-time types. Return type alone cannot distinguish overloads.

### Runtime Polymorphism (Dynamic)

Commonly achieved through **method overriding** and interface dispatch.

The implementation of an overridden method is selected at runtime according to the actual object type. In C#, `virtual`, `abstract`, and `override` support this behavior.

### Subtype Polymorphism

Allows a derived object to be treated as its base type or as an interface type it implements. This enables different objects to be handled through a common contract.

> One common contract, different implementations.

---

## Quick Comparison

| Feature | Overloading | Overriding |
| :--- | :--- | :--- |
| Resolution | Compile time | Runtime dispatch |
| Method name | Same | Same |
| Parameters | Different | Matching signature |
| Inheritance | Not required | Required |
| Purpose | Offer different parameter options | Specialize inherited behavior |

## Golden Rules

| Principle | Question to Ask |
| :--- | :--- |
| **Encapsulation** | How do I protect and control access to data? |
| **Abstraction** | How do I hide unnecessary complexity? |
| **Inheritance** | How do I reuse and extend existing behavior? |
| **Polymorphism** | How do I work with different types uniformly? |

> **Remember:** Encapsulation protects, abstraction simplifies, inheritance extends, and polymorphism unifies.

Composition, nested classes, partial classes, and sealed classes are useful additional concepts and language features, but they are not among the four traditional pillars of OOP.
