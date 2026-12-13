using SimpleRPG.Models.Characters;
using SimpleRPG.Models.Resources;

namespace SimpleRPG.Models.GameLogic;

public class Controls
{
    private List<string> GlobalInputs;
    private Character Player { get; set; }
    private Enemy Enemy { get; set; }

    public Controls(Character player, Enemy enemy)
    {
        GlobalInputs = new List<string>();
        GlobalInputs.AddRange("s", "stats");
        Player = player;
        Enemy = enemy;
    }

    public string Listener(List<string> specificInputs)
    {
        while (true)
        {
            string input = Console.ReadLine()?.Trim().ToLower() ?? "";

            if (GlobalInputs.Contains(input))
            {
                switch (input)
                {
                    case "s":
                        ShowControls();
                        break;
                    case "stats":
                        ShowStats();
                        break;
                }
            }
            else if (specificInputs.Contains(input))
            {
                return input;
            }
            else
            {
                Console.WriteLine(Messages.InvalidInput);
            }
        }
    }

    private void ShowControls()
    {
        Console.WriteLine();
        Console.WriteLine(Messages.Controls);
    }

    private void ShowStats()
    {
        Console.WriteLine();
        Player.PrintStats();
    }
}