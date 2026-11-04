namespace DesignPatterns.AbstractFactory;

public class LightButton : IButton     { public string Render() => "[ Light Button ]"; }
public class LightCheckbox : ICheckbox { public string Render() => "[ ] Light Checkbox"; }

public class LightThemeFactory : IThemeFactory
{
    public IButton CreateButton() => new LightButton();
    public ICheckbox CreateCheckbox() => new LightCheckbox();
}
