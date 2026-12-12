using SimpleRPG.Models.Characters;
using SimpleRPG.Models.Weapons;

namespace SimpleRPG.Tests;

public class CharacterTests
{
    [Fact]
    public void Test1()
    {
        Weapon sword = new Weapon(2);
        Mage testMage = new Mage("Mage", sword);

        int testMaxHealth = testMage.GetMaxHealth();

        Assert.Equal(8, testMaxHealth);
    }

    [Fact]
    public void CharacterInteractionTest()
    {
        var rifle = new Weapon(4);
        var fynn = new Fighter("Fynn", rifle, 2);

        fynn.TakeDamage(rifle.GetDamage());

        Assert.Equal(4 / 2, fynn.GetMaxHealth() - fynn.GetCurrentHealth());
    }

    [Fact]
    public void NoWeaponEquippedTest()
    {
        string expectedString = "Keine Waffe angelegt";
        var test = new Mage("Test", null);

        Assert.Equal(expectedString, test.GetEquippedWeaponInfo());
    }
}