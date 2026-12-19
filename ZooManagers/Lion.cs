namespace ZooManagers;
using System;
public class Lion : Animal
{
   public Lion(string name) : base(name)
   {
      
   }
   public override void MakeSoud()
   {
      Console.WriteLine($"{Name} Р-Р-Р рычит");
   }

   public override void Eat()
   {
      if(Energy >= 100)
      {
         Console.WriteLine($"Я не голоден мое энергия ровно {Energy}");
         return;
      }
      Energy += 30;
      if (Energy > 100)
      {
         Energy = 100;
      }
      Console.WriteLine($"{Name} поел. Энергия: {Energy}");
     
   }
}