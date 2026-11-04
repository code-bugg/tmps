using DesignPatterns.Prototype;

namespace DesignPatterns.Demos;

public static class PrototypeDemo
{
    public static void Run()
    {
        Console.WriteLine("== Prototype ==");
        var goblin = new Enemy { Name = "Goblin", Health = 50, Weapon = new Weapon { Name = "Dagger", Damage = 5 } };

        var elite = goblin.Clone();
        elite.Name = "Elite Goblin";
        elite.Health = 120;
        elite.Weapon.Damage = 15;   // does not affect the original (deep copy)

        Console.WriteLine($"  Original: {goblin}");
        Console.WriteLine($"  Clone:    {elite}");
    }
}
