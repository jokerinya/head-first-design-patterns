using SimUDuck.FlyBehaviour;
using SimUDuck.QuackBehaviour;

namespace SimUDuck;

public class ModelDuck() : Duck(new FlyNoWay(), new Quack())
{
    public override void Display()
    {
        Console.WriteLine("I'm a model duck");
    }
}
