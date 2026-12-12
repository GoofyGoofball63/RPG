using SimpleRPG.Models.Resources;
using SimpleRPG.Models.Weapons;

namespace SimpleRPG.Models.Characters;

public class Fighter : Character
{
    public int Armor { get; private set; }

    public Fighter(string name, Weapon? weapon, int armor) : base(name, weapon, HeroClass.Fighter)
    {
        Armor = armor;
        MaxHealth = CalculateMaxHealth();
        CurrentHealth = MaxHealth;
    }

    //TODO: Balancing
    protected override int CalculateMaxHealth()
    {
        int maxHealth = (Level * 10) + CharacterStats.Strength + Armor;
        return maxHealth;
    }

    //TODO: Balancing
    protected override int GetBaseAttackDamage()
    {
        return GetWeaponDamage() + Level;
    }

    //TODO: Balancing
    public override void TakeDamage(int damage)
    {
        if (CurrentHealth - (damage / 2) < 0)
        {
            CurrentHealth = 0;
        }
        else
        {
            CurrentHealth = CurrentHealth - damage / 2;
        }
    }

    public override void PrintStats()
    {
        base.PrintStats();
        Console.WriteLine(Messages.ArmorStats(Armor));
    }
}