using System;

namespace Task_05
{
    // 1
    enum WeekDays
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }

    // 3
    enum Season
    {
        Spring,
        Summer,
        Autumn,
        Winter
    }

    // 4
    [Flags]
    enum Permissions
    {
        None = 0,
        Read = 1,
        Write = 2,
        Delete = 4,
        Execute = 8
    }

    // 5
    enum Colors
    {
        Red,
        Green,
        Blue
    }

    // 2 & 7
    struct Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }

    // 6
    struct Point
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // 1
            foreach (WeekDays day in Enum.GetValues(typeof(WeekDays)))
            {
                Console.WriteLine(day);
            }

            // 2
            Person[] persons = new Person[3]
            {
                new Person("Alice", 25),
                new Person("Bob", 30),
                new Person("Charlie", 28)
            };

            foreach (Person person in persons)
            {
                Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
            }

          

            // 4
            Permissions userPermissions = Permissions.None;

            userPermissions |= Permissions.Read;
            userPermissions |= Permissions.Write;

            userPermissions |= Permissions.Execute;

            bool hasRead = (userPermissions & Permissions.Read) == Permissions.Read;
            bool hasDelete = (userPermissions & Permissions.Delete) == Permissions.Delete;
      


            // 5

            string colorInput = Console.ReadLine();

            if (Enum.TryParse(colorInput, true, out Colors color))
            {
                Console.WriteLine($"{color} is a primary color!");
            }
            else
            {
                Console.WriteLine($"{colorInput} is not a primary color.");
            }

            // 6

            Console.Write("X: ");
            double x1 = double.Parse(Console.ReadLine());
            Console.Write("Y: ");
            double y1 = double.Parse(Console.ReadLine());

            Console.Write("X: ");
            double x2 = double.Parse(Console.ReadLine());
            Console.Write("Y: ");
            double y2 = double.Parse(Console.ReadLine());

            Point point1 = new Point(x1, y1);
            Point point2 = new Point(x2, y2);

            double distance = Math.Sqrt(Math.Pow(point2.X - point1.X, 2) + Math.Pow(point2.Y - point1.Y, 2));

        }
    }
}
