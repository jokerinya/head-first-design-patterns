namespace SimUDuck.QuackBehaviour;

public class Squeak : IQuackBehaviour
{
    void IQuackBehaviour.Quack()
    {
        Console.WriteLine("Squeak!");
    }
}
