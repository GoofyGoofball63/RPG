using SimpleRPG.Models.Resources;
using SimpleRPG.Models.Weapons;

namespace SimpleRPG.Models.Characters;

public class Mage : Character
{
    public int SpellCost { get; private set; }
    private int Mana { get; set; }
    private int MaxMana { get; set; }

    public Mage(string name, Weapon? weapon) : base(name, weapon, HeroClass.Mage)
    {
        MaxMana = GetMaxMana();
        Mana = MaxMana;
    }

    //TODO: Balancing
    protected override int GetBaseAttackDamage()
    {
        return GetWeaponDamage() + Level;
    }

    //TODO: Balancing
    protected override int CalculateMaxHealth()
    {
        return Level * 6 + CharacterStats.Intelligence;
    }

    //TODO: Balancing
    private int GetMaxMana()
    {
        MaxMana = Level * 10;
        return MaxMana;
    }

    public override void PrintStats()
    {
        base.PrintStats();
        Console.WriteLine(Messages.ManaStats(MaxMana, Mana));
    }

    public override void IntroduceYourself()
    {
        base.IntroduceYourself();
        Console.WriteLine(Messages.ClassIntroduction(HeroClass));
    }

    //TODO: Balancing
    public override void TakeDamage(int amount)
    {
        amount = amount + 3; //Random Wert passt scho

        if (CurrentHealth - amount < 0)
        {
            CurrentHealth = 0;
        }
        else
        {
            CurrentHealth = CurrentHealth - amount;
        }
    }


    protected override void LevelUp()
    {
        base.LevelUp();
        GetMaxMana();
    }
}