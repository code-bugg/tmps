using DesignPatterns.Singleton;

namespace DesignPatterns.Demos;

public static class SingletonDemo
{
    public static void Run()
    {
        Console.WriteLine("== Singleton ==");
        AppLogger.Instance.Log("Application started");

        var a = AppLogger.Instance;
        var b = AppLogger.Instance;
        b.Log("Logged through a second reference");

        Console.WriteLine($"  Same instance: {ReferenceEquals(a, b)}, entries: {a.Count}\n");
    }
}
