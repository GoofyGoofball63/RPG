using SimpleRPG.Models.Characters;

namespace SimpleRPG.Models.Items;

public interface IUsableItem
{
    string Name { get; }
    int Weight { get; }

    void Use(Character target);
    
    void PrintUsedMessage();
}