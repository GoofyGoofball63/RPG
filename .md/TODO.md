# TODO

## Steuerung (`Controls`)

- [x] `[S]` zeigt neben den globalen auch die **aktuell gültigen spezifischen Eingaben** an (umgesetzt über einen Hilfetext, den der Aufrufer an `Listener` übergibt)
- [x] `Enemy` aus `Controls` entfernen
- [ ] Optional: Hilfetext-Parameter von `Listener` mit Standardwert versehen, damit Aufrufer ohne spezifische Steuerung ihn weglassen können
- [ ] Später, wenn es mehr Eingaben gibt: Taste und Beschreibung gemeinsam speichern (z. B. `Dictionary<string, string>`), damit sie nicht an zwei Stellen gepflegt werden müssen

## Gegner (`Enemy`)

- [x] Gegner kann angreifen (`Attack(Character)`, gibt den Schaden zurück)
- [x] Schaden des Gegners festlegen (zufällig `Level − 1` bis `Level + 1`, bei Level 1 nur 1–2)

## Fight Loop (`Battle`)

- [x] `IsAlive` für `Character` und `Enemy`
- [x] Schleife: läuft, solange Spieler **und** Gegner leben
- [x] Spielerzug: `Listener` → `HandlePlayerAction`
- [x] Spieler beginnt, Züge wechseln über `IsPlayerTurn`
- [x] Gegnerzug: `Enemy.Attack(Player)` im `else`-Zweig aufrufen und Schaden ausgeben
- [ ] Angezeigten Schaden im Gegnerzug korrigieren: Statt `Enemy.GetAttackDamage()` (würfelt neu) den Rückgabewert von `Enemy.Attack(Player)` ausgeben. Fighter (halber Schaden) und Mage (+2) bekommen dabei trotzdem anderen Schaden; dafür müsste `TakeDamage` den tatsächlichen Schaden zurückgeben
- [x] Nach der Schleife: Sieger ausgeben
- [ ] Optional: Bedingung nach der Schleife auf `if (Player.IsAlive)` vereinfachen
- [ ] Optional: `IsPlayerTurn` mit einer Zeile und `!` umschalten statt in beiden Zweigen
- [ ] Optional: `Tutorial()` gibt zurück, ob der Spieler gewonnen hat

## Kampfaktionen

- [ ] Angriff des Spielers: angerichteten Schaden anzeigen (`DealDamage` gibt dafür den Schaden zurück statt `void`)
- [ ] Item benutzen als spezifische Eingabe
  - [ ] Inventar anzeigen und Index abfragen
  - [ ] Ungültigen Index abfangen (`UseItem` wirft sonst eine Exception)

## Tutorial

- [ ] Kampfaktionen vor der ersten Eingabe anzeigen (z. B. `[A]: Gegner angreifen`)
- [x] Abschlussnachricht bei Sieg/Niederlage
- [ ] Optional: Belohnung nach Sieg (`GetExperience`)

## GameManager / Spielablauf

- [ ] Null-Warnung bei `new Battle(PlayerCharacter, Enemy)` beheben (`PlayerCharacter` ist `Character?`)
- [ ] Ablauf nach dem Tutorial festlegen (nächster Kampf, Game Over, Beenden)
- [ ] `Console.ReadLine()` am Ende von `StartTutorial` ersetzen, sobald es einen echten Ablauf gibt

## Fehler / Aufräumen

- [x] `Messages.PlayerTakeDamage`: `()` hinter `GetCurrentHealth` und `GetMaxHealth` ergänzen (sonst wird statt der Zahl der Methodentyp ausgegeben)
- [ ] Tippfehler `TutorialIntrdouction` → `TutorialIntroduction`
- [ ] Einträge in `Messages` von `static string` auf `const string` umstellen (`GameOver`, `BattleIntroduction`, `ControlExplanationMenu`, `BattleExplanation`, `Controls`, `BattleSpecificInputs`)
- [ ] Überflüssiges `$` bei `BattleSpecificInputs` und `BattleExplanation` entfernen
