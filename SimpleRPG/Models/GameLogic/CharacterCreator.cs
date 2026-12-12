using SimpleRPG.Models.Characters;
using SimpleRPG.Models.Resources;
using SimpleRPG.Models.Weapons;

namespace SimpleRPG.Models.GameLogic;

public class CharacterCreator
{
    private List<Weapon>? StartWeaponList;
    private Character? PlayerCharacter { get; set; }

    public Character Create()
    {
        PlayerCharacter = InitPlayerCharacter();
        StartWeaponList = GetStartWeaponList();
        GetStartWeapon();
        return PlayerCharacter;
    }

    private Character InitPlayerCharacter()
    {
        string? charName;
        do
        {
            Console.Clear();
            Console.WriteLine(Messages.EnterHeroName);
            charName = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(charName));

        while (true)
        {
            Console.Clear();
            Console.WriteLine(Messages.ChooseClass(charName));
            if (Enum.TryParse(Console.ReadLine(), true, out HeroClass heroClass)
                && Enum.IsDefined(heroClass))
            {
                Console.WriteLine(Messages.ClassSelected(heroClass, charName));
                return CreateCharacter(heroClass, charName);
            }
            Console.WriteLine(Messages.InvalidInput);
        }
    }

    private Character CreateCharacter(HeroClass heroClass, string charName)
    {
        switch (heroClass)
        {
            case HeroClass.Mage:
                return new Mage(charName, null);
            case HeroClass.Fighter:
                //TODO: Balancing
                return new Fighter(charName, null, 2);
            default:
                throw new ArgumentException($"Unbekannte Klasse");
        }
    }

    private List<Weapon> GetStartWeaponList()
    {
        List<Weapon> startWeaponList = new List<Weapon>();

        for (int i = 0; i < 5; i++)
        {
            startWeaponList.Add(new Weapon(Random.Shared.Next(1, 4)));
        }

        return startWeaponList;
    }

    private void GetStartWeapon()
    {
        Console.Clear();
        Console.WriteLine(Messages.ChooseStartWeapon);
        Console.WriteLine();

        for (int i = 0; i < StartWeaponList?.Count; i++)
        {
            Console.WriteLine(Messages.WeaponOption(i + 1, StartWeaponList[i].GetName(), StartWeaponList[i].GetDamage()));
        }

        while (true)
        {
            string? userInput = Console.ReadLine();

            if (int.TryParse(userInput, out int pick)
                && pick > 0 && pick <= StartWeaponList?.Count)
            {
                PlayerCharacter?.EquipWeapon(StartWeaponList[pick - 1]);
                break;
            }
            else
            {
                Console.WriteLine(Messages.NotValid(userInput));
            }
        }
    }
}