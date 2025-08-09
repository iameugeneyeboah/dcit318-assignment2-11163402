using System;

namespace AbstractClassesApp
{
    abstract class Shape
    {
        public abstract double GetArea();
    }

    class Circle : Shape
    {
        public double Radius { get; }
        public Circle(double radius) => Radius = radius;
        public override double GetArea() => Math.PI * Radius * Radius;
    }

    class Rectangle : Shape
    {
        public double Width { get; }
        public double Height { get; }
        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }
        public override double GetArea() => Width * Height;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("== Abstract Classes & GetArea() ==");
            var circle = new Circle(3.0);
            var rectangle = new Rectangle(4.0, 5.0);

            Console.WriteLine($"Circle: radius = {circle.Radius}, area = {circle.GetArea():F2}");
            Console.WriteLine($"Rectangle: width = {rectangle.Width}, height = {rectangle.Height}, area = {rectangle.GetArea():F2}");
        }
    }
}
