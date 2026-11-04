using DesignPatterns.FactoryMethod;

namespace DesignPatterns.Demos;

public static class FactoryMethodDemo
{
    public static void Run()
    {
        Console.WriteLine("== Factory Method ==");
        var data = new Dictionary<string, string> { ["name"] = "Ilie", ["group"] = "FAF-241" };

        foreach (ExporterCreator creator in new ExporterCreator[] { new JsonExporterCreator(), new CsvExporterCreator() })
        {
            Console.WriteLine($"  {creator.GetType().Name}:");
            Console.WriteLine(creator.ExportReport(data));
        }
        Console.WriteLine();
    }
}
