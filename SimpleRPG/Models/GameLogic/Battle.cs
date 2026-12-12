using SimpleRPG.Models.Characters;
using SimpleRPG.Models.Resources;

namespace SimpleRPG.Models.GameLogic;

public class Battle
{
    private bool IsPlayerTurn;
    private Character Player { get; set; }
    private Enemy Enemy { get; set; }
    private List<string> SpecificInputs;

    public Battle(Character player, Enemy enemy)
    {
        Player = player;
        Enemy = enemy;

        SpecificInputs = new List<string>();
        SpecificInputs.AddRange("b");
    }

    public void Tutorial()
    {
        IsPlayerTurn = true;

        Controls controls = new Controls();

        Console.Clear();
        Console.WriteLine(Messages.BattleIntroduction);
        Console.WriteLine();
        Console.WriteLine(Messages.EnemyIntroduction(Enemy.Name, Enemy.Level, Enemy.MaxHealth));
        Console.WriteLine();
        Console.WriteLine(Messages.ControlExplanationMenu);
        string input = controls.Listener(SpecificInputs);
    }
}