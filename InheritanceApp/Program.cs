using System;

namespace InheritanceApp
{
    class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Some generic sound");
        }
    }

    class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Bark");
        }
    }

    class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Meow");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("== Inheritance & Method Overriding ==");
            var animal = new Animal();
            var dog = new Dog();
            var cat = new Cat();

            Console.Write("Animal: "); animal.MakeSound();
            Console.Write("Dog:    "); dog.MakeSound();
            Console.Write("Cat:    "); cat.MakeSound();

            Console.WriteLine();
            Console.WriteLine("Polymorphism example:");
            Animal poly = new Dog();
            Console.Write("Animal poly (new Dog()): "); poly.MakeSound();
        }
    }
}
