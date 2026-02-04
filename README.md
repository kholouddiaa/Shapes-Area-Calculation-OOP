# Shapes Area Calculation Using OOP (C#)

This project demonstrates the use of **Object-Oriented Programming (OOP)** concepts in C#, including **Inheritance**, **Polymorphism**, and **Abstraction**, through a simple geometric shapes area calculation system.

---

## 📌 Project Overview

The system models different geometric shapes such as:
- Rectangle
- Square
- Circle

Each shape is responsible for calculating its own area, while a `Picture` class manages a collection of shapes and calculates the total area.

---

## 🧠 OOP Concepts Used

- **Abstraction**  
  An abstract base class `Shape` defines a common method for calculating area.

- **Inheritance**  
  `Rectangle`, `Square`, and `Circle` inherit from the `Shape` class.

- **Polymorphism**  
  Different shapes provide their own implementation of the `CalcArea()` method.

- **Encapsulation**  
  Each class manages its own data and behavior.

---

## 🏗️ Class Structure

- `Shape` (Abstract Class)
  - `CalcArea()`

- `Rectangle : Shape`
- `Square : Rectangle`
- `Circle : Shape`

- `Picture`
  - Holds a collection of `Shape`
  - Calculates total area of all shapes

---

## ▶️ Example Usage

```csharp
Picture picture = new Picture();

picture.AddShape(new Rectangle(4, 5));
picture.AddShape(new Square(3));
picture.AddShape(new Circle(2));

Console.WriteLine("Total Areas = " + picture.CalcAllAreas());
