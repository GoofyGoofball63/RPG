Öffnen mit Obsidian!!!

``` mermaid
classDiagram

class Character {
<<abstract>>
-Name: string
#Level: int
#CurrentHealth: int
#MaxHealth: int
-Experience: int
#EquippedWeapon: Weapon?

+CalculateMaxHealth() int*
+GetBaseAttackDamage() int*
+Heal(amount: int) void
+TakeDamage(amount: int) void*
+virtual IntroduceYourself() void
+GetExperience(newExperience: int) void
+virtual EquipWeapon(weapon: weapon) void
}

class Fighter {
+CalculateMaxHealth() int
+GetBaseAttackDamage() int
+TakeDamage(amount: int) void
+override IntroduceYourself() void
+override EquipWeapon(weapon: weapon) void
}

class Mage {
+CalculateMaxHealth() int
+GetBaseAttackDamage() int
+TakeDamage(amount: int) void
+override IntroduceYourself() void
+override EquipWeapon(weapon: weapon) void
}

class IUsableItem {
<<Interface>>
+Name: string 
+Weight: int
+Use() void
}

class Potion {
+Name: string
+Weight: int
+Use(target: Character) void
}

class Poison {
+Name: string
+Weight: int
+Use(target: Character) void
}

Character --> Fighter
Character --> Mage
IUsableItem <|.. Potion
IUsableItem <|.. Poison
IUsableItem --> Character
```