
using ConsoleAppInterface;

class Program
{
    //static void Main(string[] args )
    //{
    //    IAnimal animal;

    //    animal = new Dog();
    //    animal.Eat();
    //    animal.Sleep();
    //    animal.Walk();

    //    Console.WriteLine("--------------");

    //    animal = new Cat();
    //    animal.Eat();
    //    animal.Sleep();
    //    animal.Walk();

    //    Console.ReadLine();
    //}

    static void Main(string[] args)
    {

        Console.WriteLine("Please Input....");
        string Inpute=Console.ReadLine()?.Trim();

        IAnimal animal;

        if (Inpute.Equals("Dog", StringComparison.OrdinalIgnoreCase))
        {
            animal = new Dog();
        }
        else if (Inpute.Equals("Cat", StringComparison.OrdinalIgnoreCase))
        {
            animal = new Cat();
        }
        else
        {
            animal = new Dog();
            Console.WriteLine("Not matched for default data(--)(--)(--)(--)(--)(--)(--)");
        }

        ShowAnimalData(animal);

    }

    static void ShowAnimalData(IAnimal animal)
    {
        animal.Eat();
        animal.Sleep();
        animal.Walk();
        Console.ReadLine();
    }
}

