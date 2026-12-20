namespace ZooManagers;
using System;
    public class Animal : IAnimal
    {
        public string Name { get;}
        public int Energy { get; protected set; }

        public Animal(string name)
        {
            Name = name;
            Energy = 30;
        }
        public virtual void MakeSoud()
        {
            Console.WriteLine($" {Name} издает какой то звук");
        }
        public virtual void Eat()
        {
            if(Energy >= 100)
            {
                Console.WriteLine($"Я не голоден мое энергия ровно {Energy}");
                return;
            }
            Energy += 10;
            if (Energy > 100)
            {
                Energy = 100;
            }
                Console.WriteLine($"{Name} поел. Энергия: {Energy}");
        }
    }

