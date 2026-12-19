namespace ZooManagers;

public interface IAnimal
{
    string Name { get; }
    int Energy { get;}
    void MakeSoud();
    void Eat();
}