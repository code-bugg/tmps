namespace DesignPatterns.Prototype;

public class Weapon
{
    public string Name { get; set; } = "";
    public int Damage { get; set; }
}

/// <summary>Prototype: new enemies are created by cloning a configured template.</summary>
public class Enemy : IPrototype<Enemy>
{
    public string Name { get; set; } = "";
    public int Health { get; set; }
    public Weapon Weapon { get; set; } = new();

    // Deep copy: the clone gets its own Weapon, so changing it doesn't affect the original.
    public Enemy Clone() => new()
    {
        Name = Name,
        Health = Health,
        Weapon = new Weapon { Name = Weapon.Name, Damage = Weapon.Damage }
    };

    public override string ToString() => $"{Name} (HP {Health}, {Weapon.Name} dmg {Weapon.Damage})";
}
