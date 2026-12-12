using SimpleRPG.Models.Resources;
using SimpleRPG.Models.Characters;

namespace SimpleRPG.Models.Items;

public class Potion : IUsableItem
{
    public string Name => "Heal Potion";
    public int Weight { get; private set; }

    public Potion()
    {
        Weight = 3;
    }

    public void Use(Character target)
    {
        target.Heal(5);
        PrintUsedMessage();
    }

    public void PrintUsedMessage()
    {
        Console.WriteLine(Messages.ItemUsed(Name));
    }
}