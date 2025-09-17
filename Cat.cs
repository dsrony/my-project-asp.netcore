using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppInterface
{
    internal class Cat: IAnimal
    {
        public void Eat()
        {
            Console.WriteLine("Cat is eating fish.");
        }

        public void Sleep()
        {
            Console.WriteLine("Cat is sleeping on the sofa.");
        }

        public void Walk()
        {
            Console.WriteLine("Cat is walking in the wall.");
        }
    }
}
