namespace DesignPatterns.FactoryMethod;

/// <summary>Factory Method: subclasses decide which exporter to instantiate.</summary>
public abstract class ExporterCreator
{
    protected abstract IExporter CreateExporter();

    public string ExportReport(Dictionary<string, string> data) => CreateExporter().Export(data);
}

public class JsonExporterCreator : ExporterCreator
{
    protected override IExporter CreateExporter() => new JsonExporter();
}

public class CsvExporterCreator : ExporterCreator
{
    protected override IExporter CreateExporter() => new CsvExporter();
}
