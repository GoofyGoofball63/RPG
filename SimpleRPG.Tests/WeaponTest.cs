using SimpleRPG.Models.Characters;

namespace SimpleRPG.Tests;

using SimpleRPG.Models.Weapons;

public class WeaponTest
{
    [Fact]
    public void Test1()
    {
        Weapon testWeapon = new Weapon(6);

        int damage = testWeapon.GetDamage();
        
        Assert.Equal(6, damage);
    }
}