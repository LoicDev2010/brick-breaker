# Zwischenabgabe 1 (OOA)

## Spielwahl und Technologie

| Thema | Entscheid |
| ----- | --------- |
| Spiel | C - Breakout / Brick Breaker |
| Sprache | C# (.net 11)
| Technologie | Windows Forms |
| Versionsverwaltung | Eigenes Git-Repo mit regelmässigen Commits |
| Modelle | UML mit Mermaid |

## Anforderungen

| Nr. | User Story |
| --- | ---------- |
| US1 | Als Spieler möchte ich den Schläger mit den Pfeiltasten nach links und rechts bewegen, damit ich den Ball zurückspielen kann. |
| US2 | Als Spieler möchte ich den Ball mit der Leertaste vom Schläger abschiessen, damit ich selbst bestimme, wann die Runde beginnt. |
| US3 | Als Spieler möchte ich, dass der Ball je nach Trefferpunkt am Schläger in einem anderen Winkel abprallt, damit ich gezielt Steine anspielen kann. |
| US4 | Als Spieler möchte ich verschiedene Steintypen (normal, hart, unzerstörbar, explosiv), damit das Spiel abwechslungsreich ist und ich taktisch zielen muss. |
| US5 | Als Spieler möchte ich für zerstörte Steine Punkte erhalten und Punktestand, Leben und Spielzeit sehen, damit ich meinen Fortschritt erkenne. |
| US6 | Als Spieler möchte ich drei Leben haben, damit ein verlorener Ball nicht sofort das Spiel beendet. |
| US7 | Als Spieler möchte ich Power-ups (breiter Schläger, langsamer Ball, Multiball) mit dem Schläger auffangen, damit ich einen Vorteil bekomme |
| US8 | Als Spieler möchte ich das Spiel pausieren und fortsetzen, damit ich jederzeit unterbrechen kann. |
| US9 | Als Spieler möchte ich am Spielende die Top-5-Highscores sehen, damit ich mein Ergebnis vergleichen kann. |
| US10 | Als Spieler möchte ich, dass die Highscores in einer JSON-Datei gespeichert werden, damit sie nach dem Schliessen des Spiels erhalten bleiben. |
| US11 | Als Spieler möchte ich mehrere Level mit unterschiedlichen Steinanordnungen, damit das Spiel länger spannend bleibt. |
| US12 | Als Spieler möchte ich am Spielende eine Statistik der zerstörten Steine nach Typ sehen, damit ich mein Spiel auswerten kann. |

## CRC-Cards

### Game

| Verantwortlichkeiten | Collaborators |
| --- | --- |
| Spielzustand verwalten (Start, Läuft, Pausiert, Game Over) | Level |
| Pro Tick alle Spielobjekte aktualisieren (Spielschleife) | Ball |
| Kollisionen prüfen und an die beteiligten Objekte weitergeben | Paddle |
| Leben verwalten und verlorene Bälle behandeln | PowerUp |
| Sieg und Niederlage erkennen und der Oberfläche melden | ScoreBoard |
| Spiel pausieren, fortsetzen und neu starten | HighscoreList |

### Ball

| Verantwortlichkeiten | Collaborators |
| --- | --- |
| Position, Richtung und Geschwindigkeit kennen | Paddle |
| Sich bewegen und an den Spielfeldwänden abprallen | Brick |
| Richtung bei einer Kollision ändern | Game |
| Melden, ob er unten aus dem Spielfeld gefallen ist | - |
| Geschwindigkeit ändern lassen (Power-up), innerhalb fester Grenzen | - |

### Paddle (Schläger)

| Verantwortlichkeiten | Collaborators |
| --- | --- |
| Position und Breite kennen | Ball |
| Sich nach links und rechts bewegen, ohne das Spielfeld zu verlassen | PowerUp |
| Abprallwinkel aus dem Trefferpunkt des Balls berechnen | - |
| Breite vorübergehend ändern (Power-up) | - |

### Brick (Stein, abstrakt)

| Verantwortlichkeiten | Collaborators |
| --- | --- |
| Position und Grösse kennen | Ball |
| Auf einen Treffer reagieren (je Steintyp unterschiedlich) | Level |
| Wissen, ob er zerstört ist und ob er zum Sieg zählt | Game |
| Punkte für seine Zerstörung liefern | - |
| Sich zeichnen (Farbe je Typ und Zustand) | - |

### PowerUp (abstrakt)

| Verantwortlichkeiten | Collaborators |
| --- | --- |
| Senkrecht nach unten fallen | Paddle |
| Erkennen, ob es aufgefangen wurde oder verloren ist | Ball |
| Seinen Effekt auf das Spiel anwenden (je Typ unterschiedlich) | Game |
| Den Effekt nach Ablauf der Dauer rückgängig machen | - |

### Level

| Verantwortlichkeiten | Collaborators |
| --- | --- |
| Die Steinanordnung aufbauen | Brick |
| Alle Steine des Levels verwalten | Game |
| Nachbarsteine eines Steins finden (für die Explosion) | - |
| Prüfen, ob alle zerstörbaren Steine weg sind | - |

### ScoreBoard (Punktestand)

| Verantwortlichkeiten | Collaborators |
| --- | --- |
| Punktestand und Spielzeit führen | Game |
| Punkte addieren, ohne negativ zu werden | - |
| Änderungen des Punktestands melden (Event) | - |
| Statistik der zerstörten Steine nach Typ führen | - |

### HighscoreList

| Verantwortlichkeiten | Collaborators |
| --- | --- |
| Highscore-Einträge (Name, Punkte, Zeit) halten | Game |
| Die Top 5 nach Punkten sortiert liefern | ScoreBoard |
| Prüfen, ob ein Ergebnis in die Top 5 kommt | - |
| Einträge speichern und laden (Kann: JSON-Datei) | - |

## Mermaid Aktivitätsdiagramm

```mermaid
    flowchart TD
    S((Start)) --> A[Spiel starten]
    A --> B[Ball liegt auf dem Schläger]
    B --> C[Ball mit Leertaste abschiessen]
    C --> D[Schläger bewegen und Ball zurückspielen]

    D --> E{Pause gedrückt?}
    E -- ja --> F[Spiel ist pausiert]
    F -- P oder Esc gedrückt --> D
    E -- nein --> H{Ball trifft Stein?}

    H -- ja --> I[Stein reagiert auf Treffer]
    I --> J{Stein zerstört?}
    J -- ja --> K[Punkte erhalten]
    K --> L{Power-up fällt?}
    L -- ja --> M{Power-up mit Schläger aufgefangen?}
    M -- ja --> N[Effekt wirkt]
    M -- nein --> Q
    N --> Q
    L -- nein --> Q
    J -- nein --> Q
    Q{Alle zerstörbaren Steine weg?}
    Q -- ja --> W[Gewonnen]
    Q -- nein --> P

    H -- nein --> P{Ball unten aus dem Spielfeld?}
    P -- nein --> D
    P -- ja --> R{Noch andere Bälle im Spiel?}
    R -- ja --> D
    R -- nein --> T[Ein Leben verlieren]
    T --> U{Noch Leben übrig?}
    U -- ja --> B
    U -- nein --> V[Game Over]

    W --> X[Punkte, Spielzeit und Top-5-Highscores ansehen]
    V --> X
    X --> Y{Neues Spiel?}
    Y -- ja --> A
    Y -- nein --> Z(((Ende)))
```
