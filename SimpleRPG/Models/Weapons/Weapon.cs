using System.Runtime.InteropServices;

namespace SimpleRPG.Models.Weapons;

public class Weapon
{
    public string Name { get; private set; }
    public int BaseDamage { get; private set; }

    private static readonly List<string> WeaponTypes = new()
    {
        "Kurzschwert", "Langschwert", "Dolch", "Hammer",
        "Streitaxt", "Kriegshammer", "Speer", "Hellebarde",
        "Säbel", "Krummschwert", "Morgenstern", "Streitkolben",
        "Zweihänder", "Rapier", "Sense", "Dreizack"
    };

    private static readonly List<string> Suffixes = new()
    {
        "Der Zerstörung", "Der Vernichtung", "Des Schmerzes",
        "Des Verderbens", "Der Finsternis", "Des Zorns",
        "Der Flammen", "Des Frostes", "Des Sturms",
        "Der Rache", "Des Todes", "Der Verdammnis",
        "Des Blutes", "Der Ewigkeit", "Des Wahnsinns"
    };

    public Weapon(int baseDamage)
    {
        Name = GenerateName();
        BaseDamage = baseDamage;
    }

    public Weapon(string name, int baseDamage)
    {
        Name = name;
        BaseDamage = baseDamage;
    }

    private string GenerateName()
    {
        string type = WeaponTypes[Random.Shared.Next(WeaponTypes.Count)];
        string suffix = Suffixes[Random.Shared.Next(Suffixes.Count)];
        return type + " " + suffix;
    }

    public string GetName()
    {
        return Name;
    }

    public virtual string GetStats()
    {
        return $"{Name}, {BaseDamage}";
    }

    public virtual int GetDamage()
    {
        return BaseDamage;
    }
}