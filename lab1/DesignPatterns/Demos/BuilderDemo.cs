using DesignPatterns.Builder;
using DesignPatterns.Singleton;

namespace DesignPatterns.Demos;

public static class BuilderDemo
{
    public static void Run()
    {
        Console.WriteLine("== Builder ==");
        var pc = new ComputerBuilder()
            .WithCpu("Ryzen 7 7800X3D")
            .WithRam(32)
            .WithStorage(1000)
            .WithGpu("RTX 4070")
            .Build();

        Console.WriteLine($"  {pc}");
        AppLogger.Instance.Log("Computer built");
        Console.WriteLine();
    }
}
