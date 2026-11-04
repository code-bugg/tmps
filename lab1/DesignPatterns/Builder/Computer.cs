namespace DesignPatterns.Builder;

/// <summary>The complex product assembled step by step by <see cref="ComputerBuilder"/>.</summary>
public class Computer
{
    public string Cpu { get; init; } = "";
    public int RamGb { get; init; }
    public int StorageGb { get; init; }
    public string? Gpu { get; init; }

    public override string ToString() =>
        $"CPU: {Cpu}, RAM: {RamGb} GB, Storage: {StorageGb} GB, GPU: {Gpu ?? "integrated"}";
}
