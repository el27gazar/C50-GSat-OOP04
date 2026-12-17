Console.WriteLine("El Gazar speak OOP...");

#region Theoretical Questions

//Q1 Abstraction
//a) What is Abstraction in Object-Oriented Programming?
// Abstraction means hiding the implementation details and showing only the essential features to the user.

//b) Why is abstraction considered one of the four pillars of OOP?
// Because it reduces complexity (the user deals with a simple view only), allows changing the implementation
// and supports polymorphism and loose coupling

//Q2 Abstract Classes vs. Interfaces
//a) What is the difference between an Abstract Class and an Interface?
// Abstract Class:
//   - Can have abstract methods (no body) AND normal methods with implementation.
//   - Can have fields, constructors, and access modifiers.
//   - A class can inherit from only ONE abstract class.
// Interface:
//   - Defines a contract only (methods/properties signatures).
//   - A class can implement MANY interfaces.


//b) When would you choose an Interface instead of an Abstract Class?
// - When unrelated classes need to share the same behavior (capability).
// - When a class needs to implement more than one contract

//c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
// - abstract classes:  does not support multiple class inheritance, a class can inherit from only one class 
// - interfaces: Yes. A class can implement as many interfaces as needed
#endregion