namespace DesignPatterns.AbstractFactory;

public class DarkButton : IButton     { public string Render() => "[# Dark Button #]"; }
public class DarkCheckbox : ICheckbox { public string Render() => "[x] Dark Checkbox"; }

public class DarkThemeFactory : IThemeFactory
{
    public IButton CreateButton() => new DarkButton();
    public ICheckbox CreateCheckbox() => new DarkCheckbox();
}
