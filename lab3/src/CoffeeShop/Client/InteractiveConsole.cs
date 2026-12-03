using CoffeeShop.Behavioral.Command;
using CoffeeShop.Behavioral.Observer;
using CoffeeShop.Domain;
using CoffeeShop.Structural.Adapter;

namespace CoffeeShop.Client;

/// <summary>
/// Menu-driven console. Behavior changes while the program runs, driven by user input:
/// the user picks which commands run, and can subscribe/unsubscribe observers at any moment.
/// Input and output are injected so the whole session can be tested with a StringReader.
/// </summary>
public sealed class InteractiveConsole(
    TextReader input,
    TextWriter output,
    CoffeeBuilder coffees,
    IPaymentProcessor payments)
{
    private const string Currency = "USD";

    private sealed class ObserverToggle(string name, IOrderObserver observer)
    {
        public string Name { get; } = name;
        public IOrderObserver Observer { get; } = observer;
        public bool Enabled { get; set; } = true;
    }

    private readonly List<ObserverToggle> _toggles =
    [
        new("Barista display", new BaristaDisplayObserver(output)),
        new("Customer notifier", new CustomerNotifierObserver(output)),
        new("Sales ledger", new SalesLedgerObserver())
    ];

    private int _nextOrderId = 1;
    private Order _order = null!;
    private CommandHistory _history = null!;

    public async Task RunAsync()
    {
        StartNewOrder();

        while (true)
        {
            PrintMenu();
            var choice = Prompt("> ");

            if (choice is null || choice == "0")
            {
                break;
            }

            switch (choice)
            {
                case "1": await AddCoffeeAsync(); break;
                case "2": Undo(); break;
                case "3": await CommandRunner.TryRunAsync(_history, new PayOrderCommand(_order, payments, Currency), output); break;
                case "4": await CommandRunner.TryRunAsync(_history, new AdvanceOrderCommand(_order), output); break;
                case "5": await CommandRunner.TryRunAsync(_history, new CancelOrderCommand(_order), output); break;
                case "6": StartNewOrder(); break;
                case "7": ToggleObserver(); break;
                case "8": PrintLog(); break;
                default: output.WriteLine("  Unknown option."); break;
            }
        }

        output.WriteLine("Bye!");
    }

    private void PrintMenu()
    {
        output.WriteLine();
        output.WriteLine($"Order #{_order.Id} [{_order.State.Name}]  items: {_order.Items.Count}  total: {_order.Total:0.00} {Currency}");
        output.WriteLine("  1) Add coffee   2) Undo last add   3) Pay   4) Advance   5) Cancel");
        output.WriteLine("  6) New order    7) Toggle observer 8) Command log   0) Exit");
    }

    private string? Prompt(string text)
    {
        output.Write(text);
        return input.ReadLine()?.Trim();
    }

    private async Task AddCoffeeAsync()
    {
        var kinds = Enum.GetValues<CoffeeKind>();
        output.WriteLine("  Coffee: " + string.Join("  ", kinds.Select((kind, i) => $"{i + 1}) {kind}")));
        var kindText = Prompt("  Choose: ");

        CoffeeKind? kind = null;
        if (int.TryParse(kindText, out var index) && index >= 1 && index <= kinds.Length)
        {
            kind = kinds[index - 1];
        }
        else if (Enum.TryParse<CoffeeKind>(kindText, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed))
        {
            kind = parsed;
        }

        if (kind is null)
        {
            output.WriteLine("  Unknown coffee.");
            return;
        }

        var codesText = Prompt($"  Add-ons ({string.Join(", ", coffees.AddonCodes)}; comma separated, empty for none): ") ?? "";
        var codes = codesText.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        try
        {
            var coffee = coffees.Build(kind.Value, codes);
            await CommandRunner.TryRunAsync(_history, new AddItemCommand(_order, coffee), output);
        }
        catch (ArgumentException ex)
        {
            output.WriteLine($"  {ex.Message}");
        }
    }

    private void Undo()
    {
        if (!_history.CanUndo)
        {
            output.WriteLine("  Nothing to undo.");
            return;
        }

        output.WriteLine($"  [undone]   {_history.Undo()}");
    }

    private void StartNewOrder()
    {
        _order = new Order(_nextOrderId++);
        _history = new CommandHistory();

        foreach (var toggle in _toggles.Where(t => t.Enabled))
        {
            _order.Attach(toggle.Observer);
        }
    }

    private void ToggleObserver()
    {
        for (var i = 0; i < _toggles.Count; i++)
        {
            output.WriteLine($"  {i + 1}) {_toggles[i].Name} [{(_toggles[i].Enabled ? "ON" : "OFF")}]");
        }

        if (!int.TryParse(Prompt("  Toggle which? "), out var index) || index < 1 || index > _toggles.Count)
        {
            output.WriteLine("  Unknown observer.");
            return;
        }

        var toggle = _toggles[index - 1];
        toggle.Enabled = !toggle.Enabled;

        if (toggle.Enabled)
        {
            _order.Attach(toggle.Observer);
        }
        else
        {
            _order.Detach(toggle.Observer);
        }

        output.WriteLine($"  {toggle.Name} is now {(toggle.Enabled ? "ON" : "OFF")}.");
    }

    private void PrintLog()
    {
        if (_history.Log.Count == 0)
        {
            output.WriteLine("  (no commands yet)");
            return;
        }

        foreach (var line in _history.Log)
        {
            output.WriteLine($"  {line}");
        }
    }
}
