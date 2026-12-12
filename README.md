# Ein einfaches RPG mit C#
## 🚀 Einführung in Git & den Workflow des RPG-Projekts

### 1\. Was ist Git und warum brauchen wir es?

Stellen Sie sich **Git** als eine **Zeitreisemaschine für Ihren Code** vor.

* **Definition:** Git ist ein **verteiltes Versionskontrollsystem**. Es zeichnet jede Änderung an Ihren Projektdateien auf und ermöglicht es Ihnen, zu jeder früheren Version zurückzukehren.
* **Warum wir es nutzen:**
    * **Sicherheit:** Jeder Fehler kann rückgängig gemacht werden. Nichts geht verloren.
    * **Zusammenarbeit:** Mehrere Personen können gleichzeitig an denselben Dateien arbeiten.
    * **Nachvollziehbarkeit:** Man sieht genau, **wer**, **wann** und **warum** eine bestimmte Codezeile geändert hat.

> **Merke:** **Git** ist das **Werkzeug** (die Software), **Gitlab** ist die **Plattform** (der Server), auf der wir unser gemeinsames Projekt hosten.

-----

### 2\. Die Git-Grundlagen: Drei Zustände

Git verfolgt Ihre Dateien in drei Hauptbereichen, bevor eine Änderung dauerhaft gespeichert wird (**Commit**).

| Bereich | Funktion | Entsprechende Aktion |
| :--- | :--- | :--- |
| **1. Working Directory** | Ihre Dateien auf Ihrem lokalen PC (aktueller Stand). | Sie ändern den Code in Rider. |
| **2. Staging Area** | Die Änderungen, die Sie für den nächsten Snapshot (**Commit**) **ausgewählt** haben. | `git add` oder Rider: Dateien anhaken. |
| **3. Repository (Local)** | Die gesicherten, dauerhaften Snapshots (**Commits**) in Ihrer lokalen Git-Datenbank. | `git commit` |

**Ablauf:** Code ändern $\rightarrow$ Änderungen für Speicherung auswählen $\rightarrow$ Speichern.

-----

### 3\. Unser Workflow: Isolation durch Branches (Äste)

Der wichtigste Workflow für dieses Projekt ist das Arbeiten mit **Branches**. Der Haupt-Code liegt auf dem **`main`**-Branch. **Diesen Branch bearbeiten Sie nie direkt.**

#### Was ist ein Branch?

Ein Branch ist eine **parallele Kopie** des Codes. Sie entwickeln Ihre Funktionen (Lernschritte) in Ihrem eigenen Branch (`feature/nachname-vorname-dev`). Dadurch können Sie experimentieren oder Fehler machen, ohne den Hauptcode für andere zu beschädigen.

#### Der Projekt-Workflow in 4 Schritten

1.  **Klonen & Erstellen:** Klonen Sie das Projekt. Erstellen Sie sofort Ihren **persönlichen Branch** (z. B. `feature/meier-tom-dev`).
2.  **Arbeiten & Committen:** Arbeiten Sie die Aufgaben in Ihrem Branch ab. Wenn ein Lernschritt fertig ist, **committen** Sie ihn mit einer klaren Nachricht.
3.  **Synchronisieren:** Senden Sie Ihre lokalen Commits zum Gitlab-Server. Dies sichert Ihre Arbeit.
    ```bash
    git push
    ```
4.  **Zusammenführen (Merge Request):** Wenn eine größere Lerneinheit abgeschlossen ist, erstellen Sie in Gitlab einen **Merge Request (MR)**. Dies ist die formelle Bitte, Ihren Code in den `main`-Branch zu übernehmen, nachdem der Lehrer ihn geprüft hat.

> **Regel:** Arbeiten Sie immer nur in Ihrem eigenen Branch und nutzen Sie **`git push`**, um Ihre Arbeit regelmäßig zu sichern.

-----

### 4\. Wichtige Befehle im Überblick

| Aktion | Befehl | Zweck |
| :--- | :--- | :--- |
| **Status prüfen** | `git status` | Zeigt, welche Dateien geändert wurden. |
| **Branch erstellen** | `git checkout -b <name>` | Erstellt den neuen Branch `<name>` und wechselt dorthin. |
| **Änderungen markieren**| `git add .` | Fügt *alle* geänderten Dateien zur Staging Area hinzu. |
| **Snapshot erstellen** | `git commit -m "Nachricht"` | Speichert die gestageten Änderungen dauerhaft. |
| **Hochladen** | `git push` | Sendet die lokalen Commits zum Gitlab-Server. |


## Erklärung: Was ist was in unserem Projektordner?

Stellt euch euer gesamtes Projekt wie einen **großen Aktenordner (oder ein Ringbuch)** für euer Spiel vor.

Hier ist, was die einzelnen Teile bedeuten:

### 1. Der Hauptordner (`starting-simple-dungeons-and-heroes-v2/`)

Das ist euer **ganzes Ringbuch**. Alles, was mit diesem Projekt zu tun hat, kommt hier rein: eure `README.md` (das Deckblatt) und alle "Kapitel" (eure Projekte).

### 2. Die `.sln` Datei (z.B. `starting-simple-dungeons-and-heroes-v2.sln`)

* **Was es ist:** Die **Solution-Datei** (Lösungs-Datei).
* **Analogie:** Das ist das **Inhaltsverzeichnis** eures Ringbuchs.

Diese Datei ist das "Gehirn" für Rider. Sie merkt sich: "Welche einzelnen Projekte (Kapitel) gehören zu diesem Fach?" Aktuell listet sie nur das `SimpleRPG`-Projekt auf, aber später könnten wir weitere hinzufügen.

**Wichtig:** Wenn ihr das Projekt in Rider öffnet, klickt ihr immer auf diese `.sln`-Datei.

### 3. Der Projekt-Ordner (`SimpleRPG/`)

* **Was es ist:** Ein **Projekt-Ordner**.
* **Analogie:** Das ist das **erste Kapitel** in eurem Ringbuch.

Jedes "Projekt" ist ein einzelnes, separates Bauteil. Euer Spiel `SimpleRPG` ist unser erstes Projekt.

### 4. Die `.csproj` Datei (`SimpleRPG.csproj`)

* **Was es ist:** Die **Projekt-Datei** (C-Sharp-Project).
* **Analogie:** Das ist die **Bauanleitung (oder das Deckblatt) für *dieses eine Kapitel***.

In dieser Datei (eine Art Textdatei) steht, was genau *dieses* Projekt ist:
* "Ich bin eine Konsolen-App."
* "Ich benutze .NET 8."
* "Alle `.cs`-Dateien in diesem Ordner (`SimpleRPG/`) gehören zu mir."

### 5. Die `Program.cs` Datei

* **Was es ist:** Eine C-Sharp (`.cs`) **Quellcode-Datei**.
* **Analogie:** Das sind die **eigentlichen Seiten (der Text),** die ihr schreibt!

**Das ist die wichtigste Datei für euch.** Hier schreibt ihr eure Befehle (euren Code) für das Spiel hinein. Wenn ihr auf "Start" drückt, wird der Code in dieser Datei ausgeführt.

---

### Die "geheimen" Ordner: `bin` und `obj`

Ihr werdet diese Ordner (noch) nicht sehen, aber sie tauchen im `SimpleRPG`-Ordner auf, sobald ihr das erste Mal auf den grünen Play-Button (Start) klickt:

* **`obj` (Objects):** Das sind "Notizzettel" und Zwischenschritte, die der Computer beim Übersetzen eures Codes braucht.
* **`bin` (Binary):** Hier kommt das **fertige Programm** hinein (die `.exe`-Datei für euer Spiel). Das ist das, was der Computer am Ende *ausführt*.

**Wichtige Analogie:** Stellt euch vor, ihr baut ein Möbelstück (euer Programm).
* `Program.cs` ist euer Bauplan.
* `bin` und `obj` sind die **Sägespäne und Holzabfälle**, die beim Bauen anfallen.

**Regel:** Die Sägespäne (`bin`/`obj`) brauchen wir nicht aufzubewahren (z.B. in Git). Wir können sie jederzeit neu erstellen, indem wir auf "Start" drücken.