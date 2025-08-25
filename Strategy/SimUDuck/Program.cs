using SimUDuck.FlyBehaviour;

namespace SimUDuck;

internal static class SimUDuck
{
    private static void Main(string[] args)
    {
        var mallardDuck = new MallardDuck();
        mallardDuck.PerformFly();
        mallardDuck.PerformQuack();

        var modelDuck = new ModelDuck();
        modelDuck.PerformFly();
        modelDuck.FlyBehaviour = new FlyRocketPowered();
        modelDuck.PerformFly();
    }
}
