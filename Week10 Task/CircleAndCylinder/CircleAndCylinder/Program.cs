using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircleAndCylinder
{
    public class Animal
    {
        protected string name;
        public Animal(string name)
        {
            this.name = name;
        }
        public virtual void greets()
        {

        }
        public override string ToString()
        {
            return $"Name: {name}";
        }
    }
    public class Mammal : Animal
    {
        public Mammal(string name) : base(name)
        {
            
        }
        public override string ToString()
        {
            return $"Name: {name}";
        }
    }
    public class Cat : Mammal
    {
        public Cat(string name) : base(name)
        {

        }
        public override void greets()
        {
            Console.WriteLine("Meow  Meow");
        }
        public override string ToString()
        {
            return $"Name: {name}";
        }
    }
    public class Dog : Mammal
    {
        public Dog(string name) : base(name)
        {

        }
        public override void greets()
        {
            Console.WriteLine("Woof Woof");
        }
        public void greets(Dog Another)
        {
            Console.WriteLine("Woooof Woooof");
        }
        public override string ToString()
        {
            return $"Name: {name}";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Animal> animal = new List<Animal>();
            animal.Add(new Dog("Husky"));
            animal.Add(new Dog("PitBull"));
            animal.Add(new Cat("Sphynx"));
            animal.Add(new Cat("Persion_Cat"));
            foreach (Animal a in animal)
            {
                Console.WriteLine(a.ToString());
                a.greets();
            }
            Dog d1 = new Dog("Kutta");
            Dog d2 = new Dog("Rocky");
            d1.greets(d2);
        }
    }
}
