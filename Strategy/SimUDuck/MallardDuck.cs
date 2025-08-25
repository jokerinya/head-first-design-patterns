using SimUDuck.FlyBehaviour;
using SimUDuck.QuackBehaviour;

namespace SimUDuck;

public class MallardDuck() : Duck(new FlyWithWings(), new Quack())
{
    public override void Display()
    {
        Console.WriteLine("I'm a real Mallard duck");
    }
}
