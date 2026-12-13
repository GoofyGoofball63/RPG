using SimpleRPG.Models.Resources;
using SimpleRPG.Models.Items;
using SimpleRPG.Models.Weapons;

namespace SimpleRPG.Models.Characters;

public abstract class Character
{
    private string Name { get; }
    protected int Level { get; private set; }
    protected int CurrentHealth { get; set; }
    protected int MaxHealth { get; set; }
    private int Experience { get; set; }
    protected Weapon? EquippedWeapon { get; private set; }
    protected Stats CharacterStats { get; }
    protected HeroClass HeroClass { get; set; }
    public List<IUsableItem> Inventory { get; protected set; }
    public bool IsAlive => CurrentHealth > 0;

    protected Character(string name, Weapon? weapon, HeroClass heroClass)
    {
        Name = name;
        Level = 1;
        EquippedWeapon = weapon;
        HeroClass = heroClass;
        CharacterStats = new Stats(Level, heroClass);
        Inventory = new List<IUsableItem>();

        Experience = 0;
        MaxHealth = CalculateMaxHealth();
        CurrentHealth = MaxHealth;
    }

    public void UseItem(int index, Character target)
    {
        if (index >= 0 && index < Inventory.Count)
        {
            IUsableItem item = Inventory[index];
            item.Use(target);
            Inventory.RemoveAt(index);
        }
        else
        {
            throw new ArgumentException($"Kein gültiger Index {index} gefunden");
        }
    }

    public virtual void PrintStats()
    {
        Console.WriteLine(Messages.CharacterStats(Name, Level, CurrentHealth, MaxHealth, Experience));
        Console.WriteLine(Messages.EquippedWeaponStats(EquippedWeapon?.Name, EquippedWeapon?.GetDamage()));
        Console.WriteLine(Messages.AttributeStats(CharacterStats.Intelligence, CharacterStats.Strength));
    }

    public void GetExperience(int newExperience)
    {
        int currentLevel = Level;
        Experience += newExperience;
        //TODO: Balancing
        Level = (int)Math.Floor(Math.Sqrt(Experience / 50 + 0.25) + 0.5);

        if (Level > currentLevel)
        {
            LevelUp();
        }
    }

    protected abstract int CalculateMaxHealth();

    protected abstract int GetBaseAttackDamage();

    protected int GetWeaponDamage()
    {
        if (EquippedWeapon == null)
        {
            return 0;
        }
        else
        {
            return EquippedWeapon.GetDamage();
        }
    }

    public virtual void IntroduceYourself()
    {
        Console.WriteLine(Messages.Introduction(Name, Level, MaxHealth, EquippedWeapon?.Name));
    }

    public virtual void TakeDamage(int amount)
    {
        CurrentHealth -= amount;
        if (CurrentHealth < 0)
        {
            CurrentHealth = 0;
        }
    }

    public void Heal(int amount)
    {
        CurrentHealth += amount;
        if (CurrentHealth > MaxHealth) CurrentHealth = MaxHealth;
    }

    public void EquipWeapon(Weapon newWeapon)
    {
        EquippedWeapon = newWeapon;
    }

    public virtual void DealDamage(Enemy enemy)
    {
        enemy.TakeDamage(GetBaseAttackDamage());
    }

    protected virtual void LevelUp()
    {
        CharacterStats.UpdateStats(Level);
        MaxHealth = CalculateMaxHealth();
        CurrentHealth = MaxHealth;
    }

    public string GetEquippedWeaponInfo()
    {
        if (EquippedWeapon != null)
        {
            return EquippedWeapon.GetStats();
        }
        else
        {
            return Messages.NoWeaponEquipped;
        }
    }

    public int GetMaxHealth()
    {
        return MaxHealth;
    }

    public int GetCurrentHealth()
    {
        return CurrentHealth;
    }
}