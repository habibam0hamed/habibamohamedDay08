using System;
using System.Collections.Generic;

namespace Task08Solution
{
    // ===========================================================
    //  PART 01 - Problem 1: IVehicle Interface
    // ===========================================================

    public interface IVehicle
    {
        void StartEngine();
        void StopEngine();
    }

    public class Car : IVehicle
    {
        public string Brand { get; set; }
        public Car(string brand) { Brand = brand; }

        public void StartEngine() => Console.WriteLine($"{Brand} car engine started.");
        public void StopEngine() => Console.WriteLine($"{Brand} car engine stopped.");
    }

    public class Bike : IVehicle
    {
        public string Model { get; set; }
        public Bike(string model) { Model = model; }

        public void StartEngine() => Console.WriteLine($"{Model} bike engine started.");
        public void StopEngine() => Console.WriteLine($"{Model} bike engine stopped.");
    }

    /*
     * QUESTION: Why code against an interface rather than a concrete class?
     *
     * When you write:   IVehicle v = new Car("Toyota");
     * instead of:       Car v = new Car("Toyota");
     *
     * You gain:
     *   1. Flexibility  — swap Car for Bike without changing any calling code.
     *   2. Loose Coupling — the caller only knows about the IVehicle contract.
     *   3. Testability  — easily mock IVehicle in unit tests.
     *   4. Extensibility — add new vehicle types without modifying existing code (Open/Closed Principle).
     *
     * This is the principle: "Code against abstraction, not concreteness."
     */

    // ===========================================================
    //  PART 01 - Problem 2: Abstract class Shape vs Interface
    // ===========================================================

    public abstract class Shape
    {
        // Abstract — no body, every subclass MUST implement
        public abstract double GetArea();

        // Non-abstract — shared behaviour, subclasses may or may not override
        public void Display()
        {
            Console.WriteLine($"[{GetType().Name}] Area = {GetArea():F2}");
        }
    }

    public class RectangleShape : Shape
    {
        public double Width, Height;
        public RectangleShape(double w, double h) { Width = w; Height = h; }
        public override double GetArea() => Width * Height;
    }

    public class CircleShape : Shape
    {
        public double Radius;
        public CircleShape(double r) { Radius = r; }
        public override double GetArea() => Math.PI * Radius * Radius;
    }

    /*
     * QUESTION: When to prefer abstract class over interface?
     *
     * Use ABSTRACT CLASS when:
     *   - Subclasses share common state (fields/properties).
     *   - You want to provide partial/default implementation for subclasses.
     *   - The relationship is IS-A (Rectangle IS-A Shape, not just "behaves like one").
     *   - You need constructors or access modifiers on members.
     *
     * Use INTERFACE when:
     *   - Unrelated classes need the same contract (e.g., IComparable on Person and Product).
     *   - You need multiple inheritance of behaviour (a class can implement many interfaces).
     *   - You want to define a pure capability / role.
     *
     * Rule of thumb: "Abstract class = shared base. Interface = shared contract."
     */

    // ===========================================================
    //  PART 01 - Problem 3: IComparable on Product
    // ===========================================================

    public class Product : IComparable<Product>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }

        public Product(int id, string name, double price)
        {
            Id = id; Name = name; Price = price;
        }

        // IComparable: negative = this before other, 0 = equal, positive = this after other
        public int CompareTo(Product other)
        {
            if (other == null) return 1;
            return this.Price.CompareTo(other.Price);
        }

        public override string ToString() => $"[{Id}] {Name,-15} ${Price:F2}";
    }

    /*
     * QUESTION: How does IComparable improve flexibility in sorting?
     *
     * Implementing IComparable<Product> lets Array.Sort() and List.Sort() know
     * the "natural ordering" of Product objects (by Price here) without any extra
     * code from the caller. Benefits:
     *   - Works transparently with all BCL sorting utilities (Array.Sort, LINQ OrderBy, SortedList…).
     *   - The sorting logic lives in the class itself, keeping it cohesive.
     *   - For secondary/alternate sort orders, combine with IComparer<T> (a separate comparer class).
     */

    // ===========================================================
    //  PART 01 - Problem 4: Student with copy constructor
    // ===========================================================

    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Grade { get; set; }

        // Normal constructor
        public Student(int id, string name, double grade)
        {
            Id = id; Name = name; Grade = grade;
        }

        // Copy constructor — creates a DEEP copy
        // For primitive / value types (int, double) and immutable strings,
        // assignment is already a deep copy. For reference-type fields (e.g., arrays,
        // lists) you would clone them explicitly here.
        public Student(Student other)
        {
            Id = other.Id;
            Name = other.Name;   // string is immutable — safe
            Grade = other.Grade;
        }

        public override string ToString() => $"Student({Id}, {Name}, {Grade})";
    }

    /*
     * QUESTION: Primary purpose of a copy constructor in C#?
     *
     * C# classes are reference types. Without a copy constructor:
     *   Student a = new Student(1, "Ali", 90);
     *   Student b = a;          // b and a point to the SAME object (shallow copy)
     *   b.Name = "Sara";        // also changes a.Name!
     *
     * A copy constructor creates an independent clone:
     *   Student b = new Student(a);   // deep copy
     *   b.Name = "Sara";              // a.Name unchanged
     *
     * Essential when the class holds mutable reference-type fields (arrays, lists, etc.)
     * to prevent unintended side-effects across copies.
     */

    // ===========================================================
    //  PART 01 - Problem 5: Explicit interface implementation
    // ===========================================================

    public interface IWalkable
    {
        void Walk();
    }

    public class Robot : IWalkable
    {
        // Robot's own Walk() — called via Robot reference
        public void Walk()
        {
            Console.WriteLine("Robot walks using its own locomotion system.");
        }

        // Explicit implementation — only callable via IWalkable reference
        // Resolves naming conflict: same name, different behaviour depending on context
        void IWalkable.Walk()
        {
            Console.WriteLine("Robot fulfils IWalkable.Walk() contract — moves one step forward.");
        }
    }

    /*
     * QUESTION: How does explicit interface implementation resolve naming conflicts?
     *
     * When a class implements multiple interfaces that declare identically named methods,
     * or when the class wants different behaviour depending on the calling context,
     * explicit implementation lets you:
     *   1. Provide a class-level public method (Robot.Walk).
     *   2. Provide a separate, hidden method only accessible via the interface
     *      (((IWalkable)robot).Walk()).
     *
     * This eliminates ambiguity without renaming either method, and hides the
     * interface-specific implementation from general class consumers.
     */

    // ===========================================================
    //  PART 01 - Problem 6: Struct Account with encapsulation
    // ===========================================================

    public struct Account
    {
        private int _accountId;
        private string _accountHolder;
        private double _balance;

        public int AccountId { get => _accountId; set => _accountId = value; }
        public string AccountHolder { get => _accountHolder; set => _accountHolder = value; }
        public double Balance { get => _balance; private set => _balance = value; }

        public Account(int id, string holder, double balance)
        {
            _accountId = id;
            _accountHolder = holder;
            _balance = balance;
        }

        public void Deposit(double amount)
        {
            if (amount > 0) _balance += amount;
        }

        public override string ToString() =>
            $"Account [{_accountId}] {_accountHolder,-15} Balance: ${_balance:F2}";
    }

    /*
     * QUESTION: Key difference between encapsulation in structs vs classes?
     *
     * | Aspect           | struct                              | class                              |
     * |------------------|-------------------------------------|------------------------------------|
     * | Type             | Value type (copied on assignment)   | Reference type (shared reference)  |
     * | Default ctor     | Always exists (cannot override)     | Compiler-generated if none defined |
     * | Null             | Cannot be null                      | Can be null                        |
     * | Inheritance      | Cannot inherit from another struct  | Full inheritance chain supported   |
     * | Encapsulation    | Same private/public/property rules  | Same private/public/property rules |
     *
     * Encapsulation rules (private fields + public properties) apply identically to both.
     * The critical difference is VALUE SEMANTICS: assigning a struct copies all its data,
     * so private fields are automatically isolated between copies. With classes, multiple
     * variables can reference the same object, making protection of state via
     * encapsulation even more important.
     *
     * ABSTRACTION vs ENCAPSULATION:
     * - Encapsulation = HIDING implementation details (private fields, controlled access).
     * - Abstraction   = EXPOSING only what is necessary (interface/abstract class defines
     *   the "what", hiding the "how"). Abstraction is the GUIDELINE; encapsulation is one
     *   of the TOOLS to achieve it. Together: the user sees a clean public API and cannot
     *   depend on internal details that may change.
     */

    // ===========================================================
    //  PART 01 - Problem 7: ILogger with default implementation
    // ===========================================================

    public interface ILogger
    {
        // Default implementation (C# 8.0+)
        void Log(string message)
        {
            Console.WriteLine($"[DEFAULT LOG] {DateTime.Now:HH:mm:ss} — {message}");
        }
    }

    public class ConsoleLogger : ILogger
    {
        // Override the default — must call via ILogger reference to invoke
        public void Log(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[CONSOLE] {message}");
            Console.ResetColor();
        }
    }

    public class FileLogger : ILogger
    {
        // Does NOT override Log() — uses the default implementation
    }

    /*
     * QUESTION: How do default interface implementations affect backward compatibility?
     *
     * Before C# 8.0: Adding a new method to a published interface BROKE all existing
     * implementors (they had to add the method or fail to compile).
     *
     * With default implementations:
     *   - Existing classes that don't override the method automatically inherit the
     *     default behaviour — no breaking change.
     *   - Classes that want specialised behaviour can still override.
     *   - Library authors can evolve interfaces over time without forcing every consumer
     *     to update (binary and source compatible).
     *
     * Caveat: default methods are only accessible through the interface reference,
     * NOT through the class reference (unless the class explicitly overrides them).
     */

    // ===========================================================
    //  PART 01 - Problem 8: Book with constructor overloading
    // ===========================================================

    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }

        // 1. Default constructor
        public Book()
        {
            Title = "Untitled";
            Author = "Unknown";
        }

        // 2. Title only
        public Book(string title)
        {
            Title = title;
            Author = "Unknown";
        }

        // 3. Title + Author
        public Book(string title, string author)
        {
            Title = title;
            Author = author;
        }

        public override string ToString() => $"\"{Title}\" by {Author}";
    }

    /*
     * QUESTION: How does constructor overloading improve class usability?
     *
     * Overloading lets callers create objects with only the data they have,
     * without being forced to provide every field. This:
     *   1. Reduces boilerplate — no need to pass null/defaults for unknown fields.
     *   2. Expresses intent — Book(title) is clearer than Book(title, null, 0, null).
     *   3. Supports incremental object creation scenarios.
     *   4. Keeps the class friendly for both quick prototyping and precise usage.
     */

    // ===========================================================
    //  PART 02 — Shape Series (IShapeSeries)
    // ===========================================================

    public interface IShapeSeries
    {
        int CurrentShapeArea { get; set; }
        void GetNextArea();
        void ResetSeries();
    }

    public class SquareSeries : IShapeSeries
    {
        private int _side = 0;
        public int CurrentShapeArea { get; set; } = 0;

        public void GetNextArea()
        {
            _side++;
            CurrentShapeArea = _side * _side;
        }

        public void ResetSeries()
        {
            _side = 0;
            CurrentShapeArea = 0;
        }
    }

    public class CircleSeries : IShapeSeries
    {
        private int _radius = 0;
        public int CurrentShapeArea { get; set; } = 0;

        public void GetNextArea()
        {
            _radius++;
            CurrentShapeArea = (int)(Math.PI * _radius * _radius);
        }

        public void ResetSeries()
        {
            _radius = 0;
            CurrentShapeArea = 0;
        }
    }

    // Demonstrates "coding against the interface" — method knows nothing about
    // SquareSeries or CircleSeries; works with any IShapeSeries implementation.
    public static class SeriesPrinter
    {
        public static void PrintTenShapes(IShapeSeries series)
        {
            series.ResetSeries();
            Console.WriteLine($"--- {series.GetType().Name} (first 10 areas) ---");
            for (int i = 0; i < 10; i++)
            {
                series.GetNextArea();
                Console.Write($"{series.CurrentShapeArea,8} ");
            }
            Console.WriteLine();
        }
    }

    // ===========================================================
    //  PART 02 — Shape class with IComparable for sorting
    // ===========================================================

    public class ShapeItem : IComparable<ShapeItem>
    {
        public string Name { get; set; }
        public double Area { get; set; }

        public ShapeItem(string name, double area) { Name = name; Area = area; }

        public int CompareTo(ShapeItem other) => Area.CompareTo(other?.Area ?? 0);

        public override string ToString() => $"{Name,-12} Area={Area,8:F2}";
    }

    // ===========================================================
    //  PART 02 — Abstract GeometricShape hierarchy
    // ===========================================================

    public abstract class GeometricShape
    {
        public double Dimension1 { get; set; }
        public double Dimension2 { get; set; }

        protected GeometricShape(double d1, double d2)
        {
            Dimension1 = d1; Dimension2 = d2;
        }

        public abstract double CalculateArea();
        public abstract double Perimeter { get; }

        public override string ToString() =>
            $"{GetType().Name,-12} Area={CalculateArea(),8:F2}  Perimeter={Perimeter,8:F2}";
    }

    public class Triangle : GeometricShape
    {
        public Triangle(double @base, double height) : base(@base, height) { }

        public override double CalculateArea() => 0.5 * Dimension1 * Dimension2;

        // Approximation: using base + two equal sides (isoceles assumption)
        public override double Perimeter =>
            Dimension1 + 2 * Math.Sqrt(Math.Pow(Dimension1 / 2, 2) + Math.Pow(Dimension2, 2));
    }

    public class Rectangle2 : GeometricShape
    {
        public Rectangle2(double width, double height) : base(width, height) { }

        public override double CalculateArea() => Dimension1 * Dimension2;
        public override double Perimeter => 2 * (Dimension1 + Dimension2);
    }

    // ===========================================================
    //  PART 02 — Custom SelectionSort
    // ===========================================================

    public static class Sorter
    {
        // Generic SelectionSort — works on any int array
        public static void SelectionSort(int[] numbers)
        {
            int n = numbers.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                    if (numbers[j] < numbers[minIdx])
                        minIdx = j;

                // Swap
                int temp = numbers[i];
                numbers[i] = numbers[minIdx];
                numbers[minIdx] = temp;
            }
        }
    }

    // ===========================================================
    //  PART 02 — Factory Pattern
    // ===========================================================

    public static class ShapeFactory
    {
        public static GeometricShape CreateShape(string shapeType, double dim1, double dim2)
        {
            return shapeType.ToLower() switch
            {
                "rectangle" => new Rectangle2(dim1, dim2),
                "triangle" => new Triangle(dim1, dim2),
                _ => throw new ArgumentException($"Unknown shape type: {shapeType}")
            };
        }
    }

    // ===========================================================
    //  PART 03 BONUS: Operator Overloading
    // ===========================================================

    /*
     * OPERATOR OVERLOADING
     * ====================
     * C# lets you redefine how built-in operators (+, -, *, ==, >, <, etc.) work
     * for your custom types, making objects behave like native types syntactically.
     *
     * Syntax:
     *   public static ReturnType operator <op>(Type lhs, Type rhs) { ... }
     *
     * Example — Vector2D:
     *
     *   public class Vector2D
     *   {
     *       public double X, Y;
     *       public Vector2D(double x, double y) { X = x; Y = y; }
     *
     *       // Overload + to add two vectors
     *       public static Vector2D operator +(Vector2D a, Vector2D b)
     *           => new Vector2D(a.X + b.X, a.Y + b.Y);
     *
     *       // Overload * for scalar multiplication
     *       public static Vector2D operator *(Vector2D v, double scalar)
     *           => new Vector2D(v.X * scalar, v.Y * scalar);
     *
     *       // Overload == (must also overload != and override Equals/GetHashCode)
     *       public static bool operator ==(Vector2D a, Vector2D b)
     *           => a.X == b.X && a.Y == b.Y;
     *
     *       public static bool operator !=(Vector2D a, Vector2D b) => !(a == b);
     *
     *       public override string ToString() => $"({X}, {Y})";
     *   }
     *
     *   Usage:
     *   Vector2D v1 = new Vector2D(1, 2);
     *   Vector2D v2 = new Vector2D(3, 4);
     *   Vector2D v3 = v1 + v2;       // (4, 6) — uses overloaded +
     *   Vector2D v4 = v1 * 3;        // (3, 6) — uses overloaded *
     *   Console.WriteLine(v1 == v2); // False  — uses overloaded ==
     *
     * Rules:
     *   - Must be public static.
     *   - At least one parameter must be the containing type.
     *   - Cannot change operator precedence or associativity.
     *   - If you overload == you MUST also overload != (and ideally Equals/GetHashCode).
     *   - Comparison operators must come in pairs: (<, >) and (<=, >=).
     *
     * Common use cases: math types (Vector, Matrix, Complex), money types,
     * fraction/rational number types, big integers.
     *
     * Connection to IComparable / IComparer:
     *   Operator overloading handles the SYNTAX (v1 < v2).
     *   IComparable handles the SEMANTIC CONTRACT used by sorting utilities.
     *   Both should agree on ordering when both are implemented.
     */

    // ===========================================================
    //  MAIN PROGRAM
    // ===========================================================

    class Program
    {
        static void Main(string[] args)
        {
            // ── Problem 1: IVehicle ─────────────────────────────────
            Banner("PROBLEM 1: IVehicle Interface");
            IVehicle[] vehicles = { new Car("Toyota"), new Bike("Yamaha") };
            foreach (var v in vehicles) { v.StartEngine(); v.StopEngine(); }

            // ── Problem 2: Abstract Shape ───────────────────────────
            Banner("PROBLEM 2: Abstract Shape vs Interface");
            Shape[] shapes = { new RectangleShape(4, 5), new CircleShape(3) };
            foreach (var s in shapes) s.Display();

            // ── Problem 3: IComparable Product sort ─────────────────
            Banner("PROBLEM 3: Product Sort via IComparable");
            Product[] products = {
                new Product(1, "Laptop",  1200.00),
                new Product(2, "Mouse",     25.00),
                new Product(3, "Monitor",  350.00),
                new Product(4, "Keyboard",  75.00)
            };
            Array.Sort(products);
            foreach (var p in products) Console.WriteLine(p);

            // ── Problem 4: Copy constructor ─────────────────────────
            Banner("PROBLEM 4: Copy Constructor – Shallow vs Deep");
            Student s1 = new Student(1, "Ali", 95.5);
            Student s2 = new Student(s1);           // deep copy via copy constructor
            s2.Name = "Sara";
            s2.Grade = 88.0;
            Console.WriteLine($"Original : {s1}");
            Console.WriteLine($"Deep copy: {s2}");

            // Shallow copy example (reference copy — without copy constructor)
            Console.WriteLine("\n-- Shallow copy (reference assignment) --");
            Student orig = new Student(99, "Original", 75.0);
            Student s3 = orig;   // s3 and orig point to the SAME object in memory
            s3.Grade = 50.0;
            Console.WriteLine($"orig after modifying s3 : {orig}");  // grade changed to 50!
            Console.WriteLine($"s3                      : {s3}");

            // ── Problem 5: Explicit interface implementation ─────────
            Banner("PROBLEM 5: Explicit Interface – Robot");
            Robot robot = new Robot();
            robot.Walk();                           // calls Robot's own Walk()
            ((IWalkable)robot).Walk();              // calls IWalkable.Walk()

            // ── Problem 6: Struct Account ────────────────────────────
            Banner("PROBLEM 6: Struct Account – Encapsulation");
            Account acc = new Account(101, "John Doe", 1000.00);
            acc.Deposit(250.50);
            Console.WriteLine(acc);

            // ── Problem 7: ILogger with default implementation ───────
            Banner("PROBLEM 7: ILogger – Default vs Overridden");
            ILogger consoleLogger = new ConsoleLogger();
            ILogger fileLogger = new FileLogger();   // uses default
            consoleLogger.Log("User logged in.");
            fileLogger.Log("Config loaded.");

            // ── Problem 8: Book constructor overloading ──────────────
            Banner("PROBLEM 8: Book – Constructor Overloading");
            Book b1 = new Book();
            Book b2 = new Book("Clean Code");
            Book b3 = new Book("Design Patterns", "GoF");
            Console.WriteLine(b1);
            Console.WriteLine(b2);
            Console.WriteLine(b3);

            // ── Part 02: Shape Series ────────────────────────────────
            Banner("PART 02: IShapeSeries – Square & Circle");
            SeriesPrinter.PrintTenShapes(new SquareSeries());
            SeriesPrinter.PrintTenShapes(new CircleSeries());

            // ── Part 02: Shape IComparable sort ─────────────────────
            Banner("PART 02: ShapeItem Sort by Area");
            ShapeItem[] shapeItems = {
                new ShapeItem("Circle",    Math.PI * 4 * 4),
                new ShapeItem("Square",    25),
                new ShapeItem("Rectangle", 30),
                new ShapeItem("Triangle",  0.5 * 6 * 8),
                new ShapeItem("Circle",    Math.PI * 2 * 2),
            };
            Array.Sort(shapeItems);
            foreach (var si in shapeItems) Console.WriteLine(si);

            // ── Part 02: GeometricShape hierarchy ───────────────────
            Banner("PART 02: GeometricShape Hierarchy");
            GeometricShape[] geoShapes = {
                ShapeFactory.CreateShape("rectangle", 5, 8),
                ShapeFactory.CreateShape("triangle",  6, 4),
                ShapeFactory.CreateShape("rectangle", 3, 7),
                ShapeFactory.CreateShape("triangle",  9, 5),
            };
            foreach (var g in geoShapes) Console.WriteLine(g);

            // ── Part 02: SelectionSort ───────────────────────────────
            Banner("PART 02: Custom SelectionSort on shape areas");
            int[] areas = new int[geoShapes.Length];
            for (int i = 0; i < geoShapes.Length; i++)
                areas[i] = (int)geoShapes[i].CalculateArea();

            Console.WriteLine("Before: " + string.Join(", ", areas));
            Sorter.SelectionSort(areas);
            Console.WriteLine("After : " + string.Join(", ", areas));

            Banner("END OF TASK 08 SOLUTION");
        }

        static void Banner(string title)
        {
            Console.WriteLine($"\n{'=',-60}");
            Console.WriteLine($"  {title}");
            Console.WriteLine(new string('=', 60));
        }
    }
}

// ===========================================================
//  PART 02 — Written Answers
// ===========================================================

/*
 ╔══════════════════════════════════════════════════════════════╗
 ║  1. LinkedIn Article Talking Points: Abstract Classes        ║
 ╚══════════════════════════════════════════════════════════════╝

 Title: "Abstract Classes in C# — The Bridge Between Design and Code"

 Key points for the article:
 • An abstract class is a blueprint that cannot be instantiated.
 • It can contain both abstract methods (no body) and concrete methods (with body).
 • It enforces a contract on all derived classes while sharing reusable logic.
 • Real-world analogy: a Vehicle blueprint — every vehicle has a speed,
   but "starting an engine" differs for a car vs a bicycle.
 • Contrast with interfaces: abstract classes provide IS-A relationships
   and allow state (fields); interfaces define CAN-DO contracts.
 • When to use: when subclasses share code AND a common identity.
 • C# only allows single abstract class inheritance, but multiple interfaces.

 ╔══════════════════════════════════════════════════════════════╗
 ║  2. Coding Against Interface vs Concreteness                 ║
 ╚══════════════════════════════════════════════════════════════╝

 "Code against an interface" means:
   Declare variables, parameters, and return types using the interface type,
   NOT the concrete class type.

   ❌  Car c = new Car("BMW");
       c.StartEngine();          // tied to Car forever

   ✅  IVehicle v = new Car("BMW");
       v.StartEngine();          // tomorrow, swap to new ElectricCar() — zero change here

 "Code against abstraction not concreteness" is the broader principle:
   Depend on abstract types (interfaces, abstract classes) rather than concrete
   implementations. This enables:
     • Substitutability (Liskov Substitution Principle)
     • Dependency Injection (pass ILogger instead of FileLogger)
     • Testability (mock IVehicle in unit tests)
     • Extensibility (add new implementors without changing callers)

 ╔══════════════════════════════════════════════════════════════╗
 ║  3. Abstraction as a Guideline                               ║
 ╚══════════════════════════════════════════════════════════════╝

 Abstraction = Show only WHAT is necessary, hide HOW it works.

 As a design guideline it means:
   - Define clear boundaries between modules via interfaces/abstract classes.
   - Consumers depend on the contract, not the implementation.
   - Internal changes to a class don't ripple through the system.

 How we implement abstraction with the tools we've studied:
   • Interface         — pure contract (IVehicle, ILogger, IShapeSeries)
   • Abstract class    — partial contract + shared state (Shape, GeometricShape)
   • Access modifiers  — private fields enforce abstraction at the member level
                         (as shown in TypeA.cs: private A, protected C, internal D)
   • Properties        — hide field storage behind a controlled public API
   • Encapsulation     — the mechanism; abstraction is the goal it serves

 Relation between Abstraction and Encapsulation:
   Encapsulation is a TOOL to achieve Abstraction.
   Encapsulation hides the DATA (private fields + public properties).
   Abstraction hides the BEHAVIOUR details behind an interface or abstract type.
   Together: users see a clean public surface and cannot depend on internals.
*/
