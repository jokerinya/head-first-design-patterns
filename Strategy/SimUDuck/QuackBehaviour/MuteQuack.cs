namespace SimUDuck.QuackBehaviour;

public class MuteQuack : IQuackBehaviour
{
    void IQuackBehaviour.Quack()
    {
        Console.WriteLine("<< Silence >>");
    }
}
