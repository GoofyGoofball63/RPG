namespace SimpleRPG.Models.Weapons;

public class MagicWeapon : Weapon
{
    private int MagicBonus { get; set; }
    private Element ElementType { get; set; }

    public MagicWeapon(string name, int baseDamage, int magicBonus, Element elementType) : base(name, baseDamage)
    {
        MagicBonus = magicBonus;
        ElementType = elementType;
    }

    public override string GetStats()
    {
        return $"{Name}, {BaseDamage}, {MagicBonus}, {ElementType}";
    }

    public override int GetDamage()
    {
        return base.GetDamage() + MagicBonus;
    }

    public void ElementEffect()
    {
        switch (ElementType)
        {
            case Element.Air:
                break;
            case Element.Fire:
                break;
            case Element.Earth:
                break;
            case Element.Water:
                break;
        }
    }
}