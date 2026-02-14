#region p1
//using System;

//struct Point
//{
//    public int X;
//    public int Y;

//    // Parameterized constructor
//    public Point(int x, int y)
//    {
//        X = x;
//        Y = y;
//    }

//    // Override ToString()
//    public override string ToString()
//    {
//        return $"({X}, {Y})";
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        // Using default constructor (implicit)
//        Point p1 = new Point();
//        Console.WriteLine(p1);   // (0, 0)

//        // Using parameterized constructor
//        Point p2 = new Point(3, 5);
//        Console.WriteLine(p2);   // (3, 5)
//    }
//}
#endregion
#region p2
//namespace MyProject
//{
//    public class TypeA
//    {
//        private int F = 10;    // Only inside this class
//        internal int G = 20;   // Anywhere in the same project
//        public int H = 30;     // Anywhere

//        // Method inside the same class
//        public void PrintInsideClass()
//        {
//            Console.WriteLine(F); // ✔ allowed
//            Console.WriteLine(G); // ✔ allowed
//            Console.WriteLine(H); // ✔ allowed
//        }
//    }
//}

#endregion
#region p3
//using System;

//struct Employee
//{
//    // Private attributes
//    private int empId;
//    private string name;
//    private double salary;

//    // Method to set name
//    public void SetName(string empName)
//    {
//        name = empName;
//    }

//    // Method to get name
//    public string GetName()
//    {
//        return name;
//    }

//    // Property for EmpId
//    public int EmpId
//    {
//        get { return empId; }
//        set { empId = value; }
//    }

//    // Property for Salary
//    public double Salary
//    {
//        get { return salary; }
//        set { salary = value; }
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Employee emp = new Employee();

//        emp.EmpId = 101;
//        emp.SetName("Ahmed");
//        emp.Salary = 5000;

//        Console.WriteLine("Employee ID: " + emp.EmpId);
//        Console.WriteLine("Employee Name: " + emp.GetName());
//        Console.WriteLine("Employee Salary: " + emp.Salary);
//    }
//}

#endregion
#region p4
//using System;

//struct Point
//{
//    public int X;
//    public int Y;

//    // Constructor 1: initialize X, set Y to 0
//    public Point(int x)
//    {
//        X = x;
//        Y = 0;
//    }

//    // Constructor 2: initialize X and Y
//    public Point(int x, int y)
//    {
//        X = x;
//        Y = y;
//    }

//    public override string ToString()
//    {
//        return $"({X}, {Y})";
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Point p1 = new Point(5);       // uses first constructor
//        Point p2 = new Point(3, 7);    // uses second constructor

//        Console.WriteLine(p1);
//        Console.WriteLine(p2);
//    }
//}

#endregion
#region p5
//using System;

//struct Point
//{
//    public int X;
//    public int Y;

//    // Parameterized constructor
//    public Point(int x, int y)
//    {
//        X = x;
//        Y = y;
//    }

//    // Custom ToString() method
//    public override string ToString()
//    {
//        return $"Point -> X: {X}, Y: {Y}";
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        // Create multiple points
//        Point p1 = new Point(2, 3);
//        Point p2 = new Point(5, 0);
//        Point p3 = new Point(-1, 4);

//        // Print them using overridden ToString()
//        Console.WriteLine(p1);
//        Console.WriteLine(p2);
//        Console.WriteLine(p3);
//    }
//}

#endregion
#region p6
//using System;

//// Value type: struct
//struct Point
//{
//    public int X;
//    public int Y;
//}

//// Reference type: class
//class Employee
//{
//    public string Name;
//    public double Salary;
//}

//class Program
//{
//    // Method to modify struct
//    static void ModifyPoint(Point p)
//    {
//        p.X += 10;
//        p.Y += 10;
//        Console.WriteLine("Inside ModifyPoint: " + $"({p.X}, {p.Y})");
//    }

//    // Method to modify class
//    static void ModifyEmployee(Employee e)
//    {
//        e.Salary += 1000;
//        Console.WriteLine("Inside ModifyEmployee: " + $"{e.Name}, Salary: {e.Salary}");
//    }

//    static void Main()
//    {
//        // Value type example
//        Point point1 = new Point { X = 5, Y = 5 };
//        Console.WriteLine("Before ModifyPoint: " + $"({point1.X}, {point1.Y})");
//        ModifyPoint(point1);
//        Console.WriteLine("After ModifyPoint: " + $"({point1.X}, {point1.Y})\n");

//        // Reference type example
//        Employee emp1 = new Employee { Name = "Ahmed", Salary = 5000 };
//        Console.WriteLine("Before ModifyEmployee: " + $"{emp1.Name}, Salary: {emp1.Salary}");
//        ModifyEmployee(emp1);
//        Console.WriteLine("After ModifyEmployee: " + $"{emp1.Name}, Salary: {emp1.Salary}");
//    }
//}

#endregion