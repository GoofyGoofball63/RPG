# Projektstand SimpleRPG

Diese Datei beschreibt, was das Projekt **im Moment** enthält und kann. Offene Punkte stehen in [TODO.md](TODO.md).

## Überblick

- **Typ:** Konsolenanwendung in C#
- **Framework:** .NET 10 (`net10.0`), Nullable-Referenztypen aktiviert
- **Projekte:**
  - `SimpleRPG`: das Spiel
  - `SimpleRPG.Tests`: Unit-Tests mit xUnit
- **Umfang:** 18 C#-Dateien im Spielprojekt, 910 Zeilen (510 ohne Leerzeilen, Kommentare und reine Klammerzeilen)

## Spielablauf

1. **Start:** `Program` erzeugt einen `GameManager` und ruft `GameStart()` auf.
2. **Charaktererstellung** (`CharacterCreator`):
   - Name eingeben (leere Eingaben werden abgelehnt)
   - Klasse wählen: `Mage` oder `Fighter` (Groß-/Kleinschreibung egal)
   - Startwaffe aus 5 zufällig erzeugten Waffen wählen (Schaden 1–3)
3. **Tutorial-Kampf** (`Battle.Tutorial()`):
   - Ein Gegner der Stufe 1 wird erzeugt und vorgestellt, danach werden der rundenbasierte Ablauf und die Taste `[S]` erklärt
   - Kampfschleife, solange Spieler und Gegner leben (`IsAlive`); Spieler und Gegner sind abwechselnd am Zug, der Spieler beginnt
   - Spielerzug: Mit `a` greift er an, danach wird die verbleibende Lebensenergie des Gegners angezeigt
   - Gegnerzug: Der Gegner greift mit `Enemy.Attack(Player)` an, danach wird der Schaden und die verbleibende Lebensenergie des Spielers angezeigt. **Fehler:** Der angezeigte Schaden wird mit `GetAttackDamage()` neu ausgewürfelt und entspricht nicht unbedingt dem tatsächlichen Schaden; die Klassen-Regeln von Fighter und Mage sind darin auch nicht berücksichtigt.
   - Nach dem Kampf: Bei einem Sieg erscheint „Der Gegner … ist besiegt und das Tutorial ist beendet“, sonst „Du bist gestorben“. Erfahrung gibt es noch nicht.
   - Danach wartet das Spiel auf Enter und endet

## Steuerung (`Controls`)

`Controls.Listener(...)` liest Eingaben in einer Schleife, bis eine gültige kontextspezifische Eingabe kommt. Eingaben werden von Leerzeichen bereinigt und in Kleinbuchstaben umgewandelt.

| Eingabe | Art | Wirkung |
|---|---|---|
| `s` | global | Zeigt die globalen und die aktuell gültigen spezifischen Steuerungsbefehle an |
| `stats` | global | Zeigt die Werte des Spielercharakters an |
| `a` | spezifisch (Kampf) | Greift den Gegner an |

Globale Eingaben werden in `Controls` selbst behandelt. Die aufrufende Klasse übergibt die erlaubten spezifischen Eingaben als Liste und dazu einen Hilfetext, den `[S]` mit anzeigt. Spezifische Eingaben gibt `Listener` an den Aufrufer zurück. Bei allen anderen Eingaben erscheint „Ungültige Eingabe“ und die Abfrage wiederholt sich.

## Charaktere

### `Character` (abstrakt)
Gemeinsame Basis für die Heldenklassen:
- Name, Level, aktuelle und maximale Lebensenergie, Erfahrung
- `IsAlive`: lebt, solange die Lebensenergie über 0 ist
- Ausgerüstete Waffe, Attribute (`Stats`), Klasse (`HeroClass`), Inventar
- Schaden nehmen, heilen, Waffe ausrüsten, Gegner angreifen
- Erfahrung sammeln mit automatischem Levelaufstieg (Werte und Lebensenergie werden dabei neu berechnet und aufgefüllt)
- Items aus dem Inventar benutzen
- Werte ausgeben und sich vorstellen

### `Fighter`
- Zusätzlicher Wert: Rüstung (Start: 2)
- Max. Lebensenergie: `Level × 10 + Stärke + Rüstung`
- Nimmt nur den **halben** Schaden

### `Mage`
- Zusätzliche Werte: Mana und max. Mana (`Level × 10`)
- Max. Lebensenergie: `Level × 6 + Intelligenz`
- Nimmt **2 Schaden mehr**

Bei beiden Klassen ist der Angriffsschaden `Waffenschaden + Level`.

### `Stats`
- Mage: Intelligenz `Level × 2`, Stärke `Level`
- Fighter: Intelligenz `Level`, Stärke `Level × 2`

### `Enemy`
- Eigenständige Klasse, erbt **nicht** von `Character`
- Zufälliger Name aus Präfix und Suffix (z. B. „Sumpfratte“)
- Lebensenergie: `Level × 5`
- `IsAlive`: lebt, solange die Lebensenergie über 0 ist
- Kann Schaden nehmen
- `Attack(Character)`: verursacht zufälligen Schaden von `Level − 1` bis `Level + 1` (bei Level 1: 1 oder 2) und gibt den Wert zurück. Die Klassen-Regeln von Fighter und Mage greifen dabei. Wird im Gegnerzug des Kampfes aufgerufen.
- `GetAttackDamage()`: würfelt einen Schadenswert nach derselben Regel aus, ohne ihn zu verursachen. Wird im Kampf für die Schadensanzeige benutzt.

## Waffen

- **`Weapon`:** Name und Grundschaden. Der Name wird zufällig aus Waffentyp und Zusatz erzeugt (z. B. „Säbel Der Verdammnis“) oder fest übergeben.
- **`MagicWeapon`:** erbt von `Weapon`, hat zusätzlich einen Magiebonus (wird zum Schaden addiert) und ein `Element` (Feuer, Wasser, Erde, Luft). Die Methode `ElementEffect()` existiert, hat aber noch keine Wirkung. Im Spielablauf werden keine magischen Waffen erzeugt.

## Items

- **`IUsableItem`:** Interface mit Name, Gewicht und `Use(Character target)`
- **`Potion`:** heilt 5 Lebenspunkte (Gewicht 3)
- **`Poison`:** verursacht 3 Schaden (Gewicht 5)

Items werden nur in der Testmethode `Program.TestRun()` verwendet und sind nicht in den Spielablauf eingebunden.

## Texte (`Messages`)

Alle Ausgabetexte liegen zentral in der statischen Klasse `Messages`: allgemeine Meldungen, Charaktererstellung, Waffen, Charakter- und Gegnerwerte, Items, Tutorial, Steuerung und Kampf.

## Tests

4 xUnit-Tests in `SimpleRPG.Tests`:
- Maximale Lebensenergie eines Mage
- Halbierter Schaden beim Fighter
- Meldung bei fehlender Waffe
- Schaden einer Waffe

## Ordnerstruktur

```
.
├── starting-simple-dungeons-and-heroes-v2.sln
├── .md/                 Projektdokumentation (PROJEKTSTAND.md, TODO.md)
├── SimpleRPG/
│   ├── Program.cs
│   ├── Aufgaben/        Aufgabenstellungen und UML
│   └── Models/
│       ├── Characters/  Character, Fighter, Mage, Enemy, Stats, HeroClass
│       ├── GameLogic/   GameManager, CharacterCreator, Battle, Controls
│       ├── Items/       IUsableItem, Potion, Poison
│       ├── Weapons/     Weapon, MagicWeapon, Element
│       └── Resources/   Messages
└── SimpleRPG.Tests/     CharacterTests, WeaponTest
```
