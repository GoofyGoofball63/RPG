using SimpleRPG.Models.Resources;

namespace SimpleRPG.Models.GameLogic;

public class Controls
{
    private List<string> GlobalInputs;

    public Controls()
    {
        GlobalInputs = new List<string>();
        GlobalInputs.AddRange("s");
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
        Console.WriteLine(Messages.Controls);
    }
}