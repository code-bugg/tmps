using DesignPatterns.AbstractFactory;

namespace DesignPatterns.Demos;

public static class AbstractFactoryDemo
{
    public static void Run()
    {
        Console.WriteLine("== Abstract Factory ==");
        foreach (IThemeFactory factory in new IThemeFactory[] { new LightThemeFactory(), new DarkThemeFactory() })
        {
            Console.WriteLine($"  {factory.CreateButton().Render()}  {factory.CreateCheckbox().Render()}");
        }
        Console.WriteLine();
    }
}
