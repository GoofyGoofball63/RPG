# TODO

## Steuerung (`Controls`)

- [ ] `[S]` soll neben den globalen auch die **aktuell gültigen spezifischen Eingaben** anzeigen
  - [ ] Spezifische Eingaben als `Dictionary<string, string>` übergeben (Taste → Beschreibung) statt als `List<string>`
  - [ ] In `Listener` mit `ContainsKey` prüfen
  - [ ] Dictionary an `ShowControls` weiterreichen und mit `foreach` ausgeben
  - [ ] Optional: `GlobalInputs` ebenfalls als Dictionary, dann fällt `Messages.Controls` weg
- [ ] `Enemy` aus `Controls` entfernen (wird nicht benutzt)
- [ ] Danach `Messages.BattleSpecificInputs` entfernen (wird durch das Dictionary ersetzt)

## Gegner (`Enemy`)

- [ ] Gegner muss angreifen können
  - Entscheidung: gemeinsame Basis (abstrakte Klasse/Interface) für `Character` und `Enemy` **oder** eigene `Attack(Character target)`-Methode in `Enemy`
- [ ] Schaden des Gegners festlegen (Balancing, z. B. abhängig vom Level)

## Fight Loop (`Battle`)

- [ ] `IsAlive`-Abfrage für `Character` und `Enemy`
- [ ] Schleife: läuft, solange Spieler **und** Gegner leben
- [ ] Spielerzug: Aktionen anzeigen → `Listener` → `HandlePlayerAction`
- [ ] Gegnerzug: Gegner greift automatisch an
- [ ] `IsPlayerTurn` nach jedem Zug umschalten (wird bisher nur gesetzt, nie gelesen)
- [ ] Nach jedem Angriff prüfen, ob jemand gestorben ist (toter Gegner darf nicht mehr zuschlagen)
- [ ] Nach der Schleife: Sieger ermitteln und ausgeben
- [ ] Optional: `Start()`/`Tutorial()` gibt zurück, ob der Spieler gewonnen hat

## Kampfaktionen

- [ ] Angriff: angerichteten Schaden anzeigen (`DealDamage` gibt dafür den Schaden zurück statt `void`)
- [ ] Item benutzen als spezifische Eingabe
  - [ ] Inventar anzeigen und Index abfragen
  - [ ] Ungültigen Index abfangen (`UseItem` wirft sonst eine Exception)

## Tutorial

- [ ] Kampfaktionen vor der ersten Eingabe anzeigen (z. B. `[A]: Gegner angreifen`)
- [ ] Tutorial bis zum Ende des Kampfes durchlaufen lassen (aktuell nur ein Zug)
- [ ] Abschlussnachricht bei Sieg/Niederlage
- [ ] Optional: Belohnung nach Sieg (`GetExperience`)

## GameManager / Spielablauf

- [ ] Null-Warnung bei `new Battle(PlayerCharacter, Enemy)` beheben (`PlayerCharacter` ist `Character?`)
- [ ] Ablauf nach dem Tutorial festlegen (nächster Kampf, Game Over, Beenden)
- [ ] `Console.ReadLine()` am Ende von `StartTutorial` ersetzen, sobald es einen echten Ablauf gibt

## Aufräumen

- [ ] Einträge in `Messages` von `static string` auf `const string` umstellen (`BattleIntroduction`, `ControlExplanationMenu`, `Controls`, `BattleSpecificInputs`)
- [ ] Überflüssiges `$` bei `BattleSpecificInputs` entfernen
