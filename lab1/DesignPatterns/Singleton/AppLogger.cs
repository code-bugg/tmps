namespace DesignPatterns.Singleton;

/// <summary>Singleton: one shared, lazily created, thread-safe logger.</summary>
public sealed class AppLogger
{
    private static readonly Lazy<AppLogger> _instance = new(() => new AppLogger());
    private readonly List<string> _entries = new();
    private readonly object _lock = new();

    private AppLogger() { }

    public static AppLogger Instance => _instance.Value;

    public int Count => _entries.Count;

    public void Log(string message)
    {
        var entry = $"[{DateTime.Now:HH:mm:ss}] {message}";
        lock (_lock)
        {
            _entries.Add(entry);
        }
        Console.WriteLine($"  {entry}");
    }
}
