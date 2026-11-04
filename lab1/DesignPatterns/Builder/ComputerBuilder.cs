namespace DesignPatterns.Builder;

/// <summary>Builder: fluent step-by-step construction with validation in Build().</summary>
public class ComputerBuilder
{
    private string _cpu = "";
    private int _ramGb;
    private int _storageGb;
    private string? _gpu;

    public ComputerBuilder WithCpu(string cpu) { _cpu = cpu; return this; }
    public ComputerBuilder WithRam(int gb) { _ramGb = gb; return this; }
    public ComputerBuilder WithStorage(int gb) { _storageGb = gb; return this; }
    public ComputerBuilder WithGpu(string gpu) { _gpu = gpu; return this; }

    public Computer Build()
    {
        if (string.IsNullOrWhiteSpace(_cpu) || _ramGb <= 0 || _storageGb <= 0)
            throw new InvalidOperationException("CPU, RAM and storage are required.");

        return new Computer { Cpu = _cpu, RamGb = _ramGb, StorageGb = _storageGb, Gpu = _gpu };
    }
}
