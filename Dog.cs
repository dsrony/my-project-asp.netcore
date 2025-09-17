using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppInterface
{
    internal class Dog: IAnimal
    {
        public void Eat()
        {
            Console.WriteLine("Dog is eating bones.");
        }

        public void Sleep()
        {
            Console.WriteLine("Dog is sleeping in the kennel.");
        }

        public void Walk()
        {
            Console.WriteLine("Dog is walking park.");
        }
    }
}
