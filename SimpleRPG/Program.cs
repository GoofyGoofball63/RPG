using SimpleRPG.Models.Characters;
using SimpleRPG.Models.GameLogic;
using SimpleRPG.Models.Weapons;
using SimpleRPG.Models.Items;
using SimpleRPG.Models.Resources;

namespace SimpleRPG;

public class Program
{
    private Character? PlayerCharacter { get; set; }

    public static void Main()
    {
        Program program = new Program();
        program.Run();
    }

    private void Run()
    {
        GameManager gameManager = new GameManager();
        gameManager.GameStart();
        Console.Clear();
        //PlayerCharacter = AskForCharacter();
        //PlayerCharacter.IntroduceYourself();
        //gameManager.Tutorial();
    }

    private void TestRun() //Only for testing purpose
    {
        Mage test = new Mage("Test", null);
        Potion heal = new Potion();
        Poison poison = new Poison();

        test.Inventory.AddRange(heal, poison);

        for (int i = 0; i < test.Inventory.Count; i++)
        {
            Console.WriteLine(Messages.ItemInfo(test.Inventory[i].Name, test.Inventory[i].Weight));
        }

        Console.WriteLine();
        test.PrintStats();
        Console.WriteLine();
        test.UseItem(1, test);
        Console.WriteLine();
        test.PrintStats();
        Console.WriteLine();
        test.UseItem(0, test);
        Console.WriteLine();
        test.PrintStats();
    }
}