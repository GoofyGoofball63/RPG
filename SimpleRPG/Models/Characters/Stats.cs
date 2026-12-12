namespace SimpleRPG.Models.Characters;

public class Stats
{
    public int Intelligence { get; private set; }
    public int Strength { get; private set; }
    private HeroClass HeroClass { get; set; }

    public Stats(int level, HeroClass heroClass)
    {
        HeroClass = heroClass;
        UpdateStats(level);
    }

    //TODO: Balancing
    public void UpdateStats(int level)
    {
        switch (HeroClass)
        {
            case HeroClass.Mage:
                Intelligence = level * 2;
                Strength = level;
                break;
            case HeroClass.Fighter:
                Intelligence = level;
                Strength = level * 2;
                break;
            default:
                throw new ArgumentException($"Unbekannte Klasse {HeroClass}");
        }
    }
}