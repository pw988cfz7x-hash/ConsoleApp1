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

        private void Checker()
        {
            if (sideA <= 0 || sideB <= 0 || sideC <= 0)
                throw new ArgumentException("Все стороны треугольника должны быть положительными.");

            if (sideA + sideB <= sideC || sideA + sideC <= sideB || sideB + sideC <= sideA)
                throw new ArgumentException("Не существует треугольник с такими сторонами: сумма любых двух сторон должна быть больше третьей.");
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
            double radius, width, height, sideA, sideB, sideC;

            while (true)
            {
                try
                {
                    Console.WriteLine("Калькулятор геометрических фигур");
                    Console.WriteLine("Введите данные через запятую:");
                    Console.WriteLine("- радиус круга");
                    Console.WriteLine("- ширина и высота прямоугольника");
                    Console.WriteLine("- три стороны треугольника");
                    Console.WriteLine("Пример: 5, 4, 3, 3, 4, 5");
                    string input = Console.ReadLine();
                    string[] parts = input.Split(',');
                    if (parts.Length < 6)
                        throw new FormatException("Недостаточно данных. Введите 6 чисел.");

                    radius = double.Parse(parts[0]);
                    width = double.Parse(parts[1]);
                    height = double.Parse(parts[2]);
                    sideA = double.Parse(parts[3]);
                    sideB = double.Parse(parts[4]);
                    sideC = double.Parse(parts[5]);

                    Shape circle = new Circle(radius);
                    Shape rectangle = new Rectangle(width, height);
                    Shape triangle = new Triangle(sideA, sideB, sideC);

                    Console.WriteLine("\nРезультаты:");
                    Console.WriteLine($"Площадь круга: {circle.GetArea():F2}");
                    Console.WriteLine($"Периметр круга: {circle.GetPerimeter():F2}");
                    Console.WriteLine($"Площадь прямоугольника: {rectangle.GetArea():F2}");
                    Console.WriteLine($"Периметр прямоугольника: {rectangle.GetPerimeter():F2}");
                    Console.WriteLine($"Площадь треугольника: {triangle.GetArea():F2}");
                    Console.WriteLine($"Периметр треугольника: {triangle.GetPerimeter():F2}");

                    break;
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"Ошибка формата: {ex.Message}. Попробуйте снова.\n");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка данных: {ex.Message}. Попробуйте снова.\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Неожиданная ошибка: {ex.Message}. Попробуйте снова.\n");
                }
            }
        }
    }
}