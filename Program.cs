using System;
namespace i
{
    public abstract class Shape
    {
        public abstract double GetArea();
        public abstract double GetPerimeter();
    }
    public class Circle : Shape
    {
        private double radius;
        public Circle(double radius)
        {
            this.radius = radius;
        }
        public override double GetArea()
        {
            return Math.PI * radius * radius;
        }
        public override double GetPerimeter()
        {
            return 2 * Math.PI * radius;
        }
    }
    public class Rectangle : Shape
    {
        private double width;
        private double height;
        public Rectangle(double width, double height)
        {
            this.width = width;
            this.height = height;
        }
        public override double GetArea()
        {
            return width * height;
        }
        public override double GetPerimeter()
        {
            return 2 * (width + height);
        }
    }
    public class Triangle : Shape
    {
        private double sideA;
        private double sideB;
        private double sideC;
        public Triangle(double sideA, double sideB, double sideC)
        {
            this.sideA = sideA;
            this.sideB = sideB;
            this.sideC = sideC;
            Checker();
        }
        public void Checker()
        {
            if (sideA + sideB <= sideC || sideA + sideC <= sideB || sideB + sideC <= sideA)
            {
                throw new ArgumentException("Не существует треугольник с такими сторонами.");
            }
        }


        public override double GetArea()
        {
            double s = (sideA + sideB + sideC) / 2;
            return Math.Sqrt(s * (s - sideA) * (s - sideB) * (s - sideC));
        }
        public override double GetPerimeter()
        {
            return sideA + sideB + sideC;
        }
    }
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Введите радиус круга, ширину и высоту прямоугольника, а также стороны треугольника:");
            string input = Console.ReadLine();
            string[] parts = input.Split(',');
            double radius = double.Parse(parts[0]);
            double width = double.Parse(parts[1]);
            double height = double.Parse(parts[2]);
            double sideA = double.Parse(parts[3]);
            double sideB = double.Parse(parts[4]);
            double sideC = double.Parse(parts[5]);
            Shape circle = new Circle(radius);
            Shape rectangle = new Rectangle(width, height);
            Shape triangle = new Triangle(sideA, sideB, sideC);
            Console.WriteLine("Площадь круга: " + circle.GetArea());
            Console.WriteLine("Периметр круга: " + circle.GetPerimeter());
            Console.WriteLine("Площадь прямоугольника: " + rectangle.GetArea());
            Console.WriteLine("Периметр прямоугольника: " + rectangle.GetPerimeter());
            Console.WriteLine("Площадь треугольника: " + triangle.GetArea());
            Console.WriteLine("Периметр треугольника: " + triangle.GetPerimeter());
        }
    }
}