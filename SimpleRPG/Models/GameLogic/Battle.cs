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
        SpecificInputs.AddRange("a");
    }

    public void Tutorial()
    {
        IsPlayerTurn = true;
        TutorialIntrdouction();
        Controls controls = new Controls(Player);

        while (Player.IsAlive && Enemy.IsAlive)
        {
            if (IsPlayerTurn)
            {
                string input = controls.Listener(SpecificInputs, Messages.BattleSpecificInputs);
                HandlePlayerAction(input);
                IsPlayerTurn = false;
            }
            else
            {
                Enemy.Attack(Player);
                Console.WriteLine();
                Console.WriteLine(Messages.PlayerTakeDamage(Enemy.GetAttackDamage(), Enemy, Player));

                IsPlayerTurn = true;
            }
        }

        if (Player.IsAlive && Enemy.IsAlive == false)
        {
            Console.WriteLine(Messages.TutorialWin(Enemy));
        }
        else
        {
            Console.WriteLine(Messages.GameOver);
        }
    }

    private void TutorialIntrdouction()
    {
        Console.Clear();
        Console.WriteLine(Messages.BattleIntroduction);
        Console.WriteLine();
        Console.WriteLine(Messages.EnemyIntroduction(Enemy.Name, Enemy.Level, Enemy.MaxHealth));
        Console.WriteLine();
        Console.WriteLine(Messages.BattleExplanation);
        Console.WriteLine();
        Console.WriteLine(Messages.ControlExplanationMenu);
    }

    private void HandlePlayerAction(string input)
    {
        switch (input)
        {
            case "a":
                Attack();
                break;
        }
    }

    private void Attack()
    {
        Player.DealDamage(Enemy);
        Console.WriteLine();
        Console.WriteLine(Messages.DealDamage(Enemy));
    }
}