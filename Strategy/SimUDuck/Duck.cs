using SimUDuck.FlyBehaviour;
using SimUDuck.QuackBehaviour;

namespace SimUDuck;

public abstract class Duck(IFlyBehaviour flyBehaviour, IQuackBehaviour quackBehaviour)
{
    public IFlyBehaviour FlyBehaviour { get; set; } = flyBehaviour;
    public IQuackBehaviour QuackBehaviour { get; set; } = quackBehaviour;

    public void PerformFly()
    {
        FlyBehaviour.Fly();
    }

    public void PerformQuack()
    {
        QuackBehaviour.Quack();
    }

    public void Swim()
    {
        Console.WriteLine("All ducks float, even decoys!");
    }

    public abstract void Display();

    public void SetFlyBehaviour(IFlyBehaviour fb)
    {
        FlyBehaviour = fb;
    }

    public void SetQuackBehaviour(IQuackBehaviour qb)
    {
        QuackBehaviour = qb;
    }
}
