using System;
using System.Collections.Generic;
using System.Globalization;
using ZooManagers;

List<IAnimal> animals = new List<IAnimal>();
animals.Add(new Lion("Симба"));
animals.Add(new Lion("Муфаса"));
animals.Add(new Dog("Пушок"));

string? ReadAnimalName()
{
    Console.WriteLine("Введите имя животого:");
    string? name = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(name)) ;
    {
        Console.WriteLine("Имя не должно быть пустыми");
        return null;
    }
    return name.Trim();
}

void AddAnimalMenu()
{
    Console.WriteLine("\nКого добавить?");
    Console.WriteLine("1. Льва");
    Console.WriteLine("2. Собаку");
    Console.WriteLine("0. Назад");
    string? choice = Console.ReadLine();
    switch (choice)
    {
        case "1":
            string? lionName = ReadAnimalName();
            if (lionName != null)
            {
                animals.Add(new Lion(lionName));
                Console.WriteLine($"Лев {lionName} добавлен в зоопарк.");
            }
            break;
        case "2":
            string? dogName = ReadAnimalName();
            if (dogName != null)
            {
                animals.Add(new Dog(dogName));
                Console.WriteLine($"Собака {dogName} добавлена в зоопарк.");
            }
            break;
        case "0":
            break;
        default:
            Console.WriteLine("Нет такого пункта.");
            break;
    }
    

}

void PrintAnimals(IEnumerable<IAnimal> list)
{
    bool any = false;
    foreach (var item in list)
    {
        Console.WriteLine($"- {item.Name} ({item.GetType().Name})");
        any = true;
    }
    if (!any)
    {
        Console.WriteLine("В этом списке пока никого нет");
    }
}

void showAnimalsMenu() 
{
    Console.WriteLine("\nКакой список показать?");
    Console.WriteLine("1. Всех животных");
    Console.WriteLine("2. Только львов");
    Console.WriteLine("3. Только собак");
    Console.WriteLine("0. Назад");
    string? choice = Console.ReadLine();
    switch (choice)
    {
        case "1":
            PrintAnimals(animals);
            break;
        case "2":
            PrintAnimals(animals.OfType<Lion>());
            break;
        case "3":
            PrintAnimals(animals.OfType<Dog>());
            break;
        case "0":
        
            break;
        default:
            Console.WriteLine("Такого пункта нету");
            break;
        
    }
}
void FeedAnimal()
{
    if (animals.Count == 0)
    {
        Console.WriteLine("Животые куда то делись");
        return; 
    }

    Console.WriteLine("Выберите животного");
    for (int i = 0; i < animals.Count; i++)
    {
        Console.WriteLine($"{i+1}. {animals[i].Name}");
    }
    if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= animals.Count)
    {
        animals[index - 1].Eat();
    }
    else
    {
        Console.WriteLine("Некорректный номер.");
    }
}



bool isActive = true;
while (isActive)
{
Console.WriteLine("Добро Пожаловать в  ЗооПарк выберите следующие параметры");
Console.WriteLine("1.добавить льва");
Console.WriteLine("2.показать список,");
Console.WriteLine("3.Покормить животное");
Console.WriteLine("4.выйти");
string num = Console.ReadLine();
if (!int.TryParse(num, out int num1))
{
    Console.WriteLine("Ввеедите число");
    return;
}

switch (num1)
{
    case 1:
        AddAnimalMenu();
        break;
    case 2:
        foreach (var item in animals)
        {
            Console.WriteLine($"{item.Name}");
        }
        break;
    case 3:
       FeedAnimal();
        break;
    case 4:
        isActive = false;
        break;
    default:
        Console.WriteLine("Нет такого пункта.");
        break;
    }
}
