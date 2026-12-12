using SimpleRPG.Models.Characters;
using SimpleRPG.Models.Resources;

namespace SimpleRPG.Models.GameLogic;


public class GameManager
{
    public Character? PlayerCharacter { get; private set; }
    public Enemy? Enemy { get; private set; }

    public void GameStart()
    {
        Console.Clear();
        Console.WriteLine(Messages.Welcome);
        PlayerCharacter = new CharacterCreator().Create();
        StartTutorial();
    }

    private void StartTutorial()
    {
        Enemy = new Enemy(1);
        Battle battle = new Battle(PlayerCharacter, Enemy);
        battle.Tutorial();
        Console.ReadLine();
    }
}