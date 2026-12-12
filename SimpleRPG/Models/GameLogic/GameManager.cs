using SimpleRPG.Models.Characters;
using SimpleRPG.Models.Resources;

namespace SimpleRPG.Models.GameLogic;


public class GameManager
{
    public Character? PlayerCharacter { get; private set; }

    public void GameStart()
    {
        Console.Clear();
        Console.WriteLine(Messages.Welcome);
        PlayerCharacter = new CharacterCreator().Create();
    }
}