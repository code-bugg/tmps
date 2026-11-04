using System.Text.Json;

namespace DesignPatterns.FactoryMethod;

public interface IExporter
{
    string Export(Dictionary<string, string> data);
}

public class JsonExporter : IExporter
{
    public string Export(Dictionary<string, string> data) =>
        JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
}

public class CsvExporter : IExporter
{
    public string Export(Dictionary<string, string> data) =>
        string.Join(",", data.Keys) + Environment.NewLine + string.Join(",", data.Values);
}
