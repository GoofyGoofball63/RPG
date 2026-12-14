using SimpleRPG.Models.Resources;
namespace SimpleRPG.Models.Characters;

public class Enemy
{
    private static readonly List<string> Prefixes = new()
    {
        "Sumpf", "Höhlen", "Gruft", "Nebel", "Frost", "Aas", "Gift", "Schatten", "Dornen", "Aschen"
    };

    private static readonly List<string> Suffixes = new()
    {
        "Ratte", "Wolf", "Goblin", "Spinne", "Käfer", "Kröte", "Wicht", "Schleim", "Fledermaus", "Wurm"
    };
    public string Name { get; private set; }
    public int Level { get; private set; }
    public int MaxHealth { get; private set; }
    public int Health { get; private set; }
    public bool IsAlive => Health > 0;

    public Enemy(int level)
    {
        Name = GenerateName();
        Level = level;
        //TODO: Balancing
        MaxHealth = Level * 5;
        Health = MaxHealth;
    }

    private string GenerateName()
    {
        string prefix = Prefixes[Random.Shared.Next(Prefixes.Count)];
        string suffix = Suffixes[Random.Shared.Next(Suffixes.Count)];
        return prefix + suffix;
    }

    public void PrintStats()
    {
        Console.WriteLine(Messages.EnemyStats(Name, Level, Health, MaxHealth));
    }

    public void TakeDamage(int amount)
    {
        if (Health - amount < 0)
        {
            Health = 0;
        }
        else
        {
            Health -= amount;
        }
    }

    public int Attack(Character player)
    {
        int amount;

        if (Level == 1)
        {
            amount = Random.Shared.Next(Level, Level + 2);
        }
        else
        {
            amount = Random.Shared.Next(Level - 1, Level + 2);
        }
        player.TakeDamage(amount);
        return amount;
    }

    public int GetAttackDamage()
    {
                int amount;

        if (Level == 1)
        {
            amount = Random.Shared.Next(Level, Level + 2);
        }
        else
        {
            amount = Random.Shared.Next(Level - 1, Level + 2);
        }
        return amount;
    }
}