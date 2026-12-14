using SimpleRPG.Models.Characters;

namespace SimpleRPG.Models.Resources;

public static class Messages
{
    // Allgemein
    public const string InvalidInput = "Ungültige Eingabe";
    public static string NotValid(string? input) => $"{input} ist keine gültige Eingabe";
    public static string GameOver = "Du bist gestorben";

    // Spielstart / Charaktererstellung
    public const string Welcome = "Willkommen :) \nErstelle zuerst deinen Character";
    public const string EnterHeroName = "Gib einen Namen für deinen Helden ein...";
    public static string ChooseClass(string name) => $"Wähle eine Klasse für {name}... (Mage, Fighter)";
    public static string ClassSelected(HeroClass c, string name) => $"{c} wurde als Klasse für deinen Character {name} ausgewählt";

    // Waffen
    public const string ChooseStartWeapon = "Wähle eine Startwaffe aus...";
    public const string NoWeaponEquipped = "Keine Waffe angelegt";
    public static string WeaponOption(int number, string name, int damage) => $"Waffe {number}: {name}, {damage}";

    // Charakter
    public static string CharacterStats(string name, int level, int currentHealth, int maxHealth, int experience) =>
        $"Name: {name}\nLevel: {level}\nCurrentHealth: {currentHealth}\nMaxHealth: {maxHealth}\nExperience: {experience}";
    public static string EquippedWeaponStats(string? weaponName, int? weaponDamage) =>
        $"EquippedWeapon: {weaponName}\nEquippedWeaponBaseDMG: {weaponDamage}";
    public static string AttributeStats(int intelligence, int strength) => $"Int: {intelligence}\nStr: {strength}";
    public static string Introduction(string name, int level, int maxHealth, string? weaponName) =>
        $"Ich bin {name} und bin ein Stufe {level}-Charakter. Mit {maxHealth}LP. Außerdem habe ich ein/en {weaponName}";
    public static string ClassIntroduction(HeroClass heroClass) => $"Ich bin ein {heroClass}";
    public static string ArmorStats(int armor) => $"Armor: {armor}";
    public static string ManaStats(int maxMana, int mana) => $"MaxMana: {maxMana}\nMana: {mana}";

    // Gegner
    public static string EnemyStats(string name, int level, int health, int maxHealth) => $"{name}, {level}, Leben: {health} / {maxHealth}";
    public static string EnemyIntroduction(string name, int level, int health) => $"Vor dir steht ein {name}, mit dem Level {level}, und {health} Trefferpunkten";

    // Items
    public static string ItemUsed(string itemName) => $"{itemName} wurde verwendet";
    public static string ItemInfo(string itemName, int weight) => $"{itemName}, Gewicht: {weight}";

    //Tutorial
    public static string BattleIntroduction = "Willkommen im Tutorial, hier lernst du den Grundlegenden Ablauf eines Kampfes";
    public static string ControlExplanationMenu = "Mit [S] kannst du dir jederzeit die Steuerung ansehen";
    public static string TutorialWin(Enemy enemy) => $"Der Gegner {enemy.Name} ist besiegt und das Tutorial ist beendet";
    public static string BattleExplanation = $"Das Spiel verläuft rundenbasiert und Spieler und Gegner greifen nacheinander an";

    //Controls
    public static string Controls = "[S]: Steuerung anzeigen\n[STATS]: Character Statistiken anzeigen\n";

    //Battle
    public static string BattleSpecificInputs = $"[A]: Gegner angreifen";
    public static string DealDamage(Enemy enemy) => $"Du hast {enemy.Name} angegriffen.\n{enemy.Name} hat noch {enemy.Health}/{enemy.MaxHealth}LP";
    public static string PlayerTakeDamage(int amount, Enemy enemy, Character player) => $"Du wurdest von {enemy.Name} angegriffen und hast {amount} schaden genommen ({player.GetCurrentHealth()}/{player.GetMaxHealth()}LP verbleibend)";
}