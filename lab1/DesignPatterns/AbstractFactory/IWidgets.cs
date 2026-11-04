namespace DesignPatterns.AbstractFactory;

public interface IButton   { string Render(); }
public interface ICheckbox { string Render(); }

/// <summary>Abstract Factory: creates a whole family of related products.</summary>
public interface IThemeFactory
{
    IButton CreateButton();
    ICheckbox CreateCheckbox();
}
