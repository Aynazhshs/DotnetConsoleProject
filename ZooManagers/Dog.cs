namespace ZooManagers;

public class Dog : Animal
{
    public Dog(string name) : base(name)
    {

    }

    public override void MakeSoud()
    {
        Console.WriteLine($"{Name} издает звук ГАВ-ГАВ");
    }

    public override void Eat()
    {
        if (Energy >= 100)
        {
            Console.WriteLine($"Я сыт,не хочу кушать");
            return;
        }

        Energy += 40;
        if (Energy > 100)
        {
            Energy = 100;
        }

        Console.WriteLine($"{Name} поел. Энергия: {Energy}");
    }
}