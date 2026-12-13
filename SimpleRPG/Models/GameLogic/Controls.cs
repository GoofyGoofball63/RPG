using SimpleRPG.Models.Characters;
using SimpleRPG.Models.Resources;

namespace SimpleRPG.Models.GameLogic;

public class Controls
{
    private List<string> GlobalInputs;
    private Character Player { get; set; }

    public Controls(Character player)
    {
        GlobalInputs = new List<string>();
        GlobalInputs.AddRange("s", "stats");
        Player = player;
    }

    public string Listener(List<string> specificInputs, string specificText)
    {
        while (true)
        {
            string input = Console.ReadLine()?.Trim().ToLower() ?? "";

            if (GlobalInputs.Contains(input))
            {
                switch (input)
                {
                    case "s":
                        ShowControls(specificText);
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

    private void ShowControls(string specificText)
    {
        Console.WriteLine();
        Console.WriteLine(Messages.Controls);
        Console.WriteLine(specificText);
    }

    private void ShowStats()
    {
        Console.WriteLine();
        Player.PrintStats();
    }
}