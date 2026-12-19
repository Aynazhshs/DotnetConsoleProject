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
      Console.WriteLine($"{Name} набрасывается на еду");
      base.Eat();
   }
}