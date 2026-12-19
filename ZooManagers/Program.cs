using System;
using System.Collections.Generic;
using System.Globalization;
using ZooManagers;

List<IAnimal> animals = new List<IAnimal>();
animals.Add(new Lion("Симба"));
animals.Add(new Lion("Муфаса"));

void AddLion()
{
    Console.WriteLine("Введите имя льва");
    string? name = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Введите имя");
        return;
    }

    animals.Add(new Lion(name));
    Console.WriteLine($"Лев {name} добавлен в зоопарк");
}

Console.WriteLine("Добро Пожаловать в  ЗооПарк выберите следующие параметры");
Console.WriteLine("1.добавить льва");
Console.WriteLine("2.показать список,");
Console.WriteLine("3.выйти");
string num = Console.ReadLine();
if (!int.TryParse(num, out int num1))
{
    Console.WriteLine("Ввеедите число");
    return;
}
switch (num1)
{
    case 1:
        AddLion();
        break;
    case 2:
        foreach (var item in animals)
        {
            Console.WriteLine($"{item.Name}");
        }  
        break;
    case 3:
        Environment.Exit(0);
        break;
    default:
        Console.WriteLine("Нет такого пункта.");
        break;
}