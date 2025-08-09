using System;

namespace InterfacesApp
{
    interface IMovable
    {
        void Move();
    }

    class Car : IMovable
    {
        public void Move() => Console.WriteLine("Car is moving");
    }

    class Bicycle : IMovable
    {
        public void Move() => Console.WriteLine("Bicycle is moving");
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("== Interfaces & IMovable ==");
            IMovable car = new Car();
            IMovable bike = new Bicycle();

            car.Move();
            bike.Move();

            Console.WriteLine();
            Console.WriteLine("Demonstrating polymorphism via interface:");
            IMovable[] movables = { new Car(), new Bicycle() };
            foreach (var m in movables) m.Move();
        }
    }
}
