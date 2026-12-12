using SimpleRPG.Models.Resources;
using SimpleRPG.Models.Characters;

namespace SimpleRPG.Models.Items;

public class Poison : IUsableItem
{
    public string Name => "Poison";
    public int Weight { get; private set; }

    public Poison()
    {
        Weight = 5;
    }

    public void Use(Character target)
    {
        target.TakeDamage(3);
        PrintUsedMessage();
    }

    public void PrintUsedMessage()
    {
        Console.WriteLine(Messages.ItemUsed(Name));
    }
}