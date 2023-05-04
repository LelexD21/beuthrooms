# Entwicklungszeitplan

---
- [Entwicklungszeitplan](#entwicklungszeitplan)
  - [1.	Funktionales Minimum (ca. 1 Monat)](#1funktionales-minimum-ca-1-monat)
    - [Woche 1-2 (KW17/18):](#woche-1-2-kw1718)
    - [Woche 3-4 (KW19/20):](#woche-3-4-kw1920)
  - [2.	Minimalziel (ca. 1 Monat):](#2minimalziel-ca-1-monat)
    - [Woche 5-6 (KW21/22):](#woche-5-6-kw2122)
    - [Woche 7-8 (KW23/24):](#woche-7-8-kw2324)
  - [3.	Ziel (ca. 1 Monat):](#3ziel-ca-1-monat)
    - [Woche 9-10 (KW 25/26):](#woche-9-10-kw-2526)
    - [Woche 11-12 (KW 27/28):](#woche-11-12-kw-2728)
  - [4.	Wunschziel:](#4wunschziel)
---

## 1.	Funktionales Minimum (ca. 1 Monat)

### Woche 1-2 (KW17/18):

- Konzeptausarbeitung: eine grundlegende Story, Quests und Spielmechaniken werden ausgearbeitet, Assets raussuchen
- der Spieler kann seinen Charakter durch die Welt steuern (First-Person-Controller)
- Es gibt einen Umriss der Map (Haus A), (Blender)
- Es gibt schon einige Räume aus dem A-Gebäude, die mit dem Lidar-Scan gescannt wurden
- das Monster spawnt und läuft random im Gebäude rum (erste Monster AI)
- das Monster kann den Spieler verfolgen, sobald der Spieler im Radius des Monsters ist (Monster AI)
- das Monster ist unbesiegbar
- das Spielerlebnis wird durch Hintergrundmusik und Soundeffekte unterstützt
    - Schritte
    -Verfolgungsmusik
    - „Jumpscare“- Sounds
    - Inventar Sound
    - Menü-Musik
    - weitere im Verlauf der Entwicklung
- Es gibt ein Spieler-Interface (Ausdaueranzeige, Lebensbalken)
- Es gibt ein Inventar-Interface
- Es gibt ein Menü-Interface („Neues Spiel“, „Fortfahren“, „Optionen“, „Spiel beenden“)
    - Es gibt ein Options-Interface
- der Spieler kann sterben

### Woche 3-4 (KW19/20):

- für die Map werden schon einzelne Gegenstände designt (Tische, Stühle, Lampen, Whiteboards, Schließschränke etc.)
- der Spieler kann Gegenstände, wie „Schlüssel“, „Zettel“, „Schokoriegel“, „Club-Mate“, „Batterien“ (erstmal ohne design, nur funktional)
- der Spieler kann sich nicht wehren, aber verstecken (unter Tischen/ in Schließschränken)
- Player-Spawner anfangen (1. Spawnpunkt -> später noch ausarbeiten)
- 2D Ansichten für sammelbare Items, im Inventar (Assets)
- die Interfaces werden funktional gemacht:
    - Inventar-System (Objekte einsammeln und benutzen)
    - Death-Interface (wenn der Spieler stirbt)
    - Menü (erstmal nur: Neues Spiel, Optionen, Spiel beenden)
    - Optionen (Musik leiser stellen etc.)
    - Spieler-Interface (Lebensanzeige, Ausdauerbalken, Quest-Anzeige)
    - Pausen-Interface (der Spieler kann das Spiel pausieren)
- es gibt eine Minimap (eventuell)
- Tür-Schlüssel-Mechanic implementieren (bestimmte Türen öffnen)
- „Quest-Ausarbeitung“: der Spieler muss bestimmte Gegenstände finden, um weiterzukommen (Zettel, Schlüssel) -> Mechanic implementieren
- die Map besteht aus mehreren Räumen mit Gegenständen
- Taschenlampen-Mechanic implementieren (Batterie-Leiste, neue Batterie einsetzen etc.)
- 1.Release?

---
## 2.	Minimalziel (ca. 1 Monat):

### Woche 5-6 (KW21/22):
- Zettel unterstützen den Spielverlauf
- die Gegenstände haben ein Design (Batterien, Club-Mate, Schlüssel etc.)
- das Monster hat ein Design
- einige Jumpscares implementieren (Scripted Events):
    - Whiteboard geht auf einmal an
    - ein „Boo“-Schild xD
    - Silhouette im Flur, wenn man näher rangeht, dann ist diese wieder weg
    - Lampe fällt runter
    - etc. 
- Map-Design erweitern:
    - flackernde Lichter implementieren
    - kaputte Wände, Böden etc.
    - Nebel
    - etc.
- Shortcuts für Gegenstände, z.B.: Club-Mate, Schokoriegel
- kleines Tutorial zur Steuerung und den Spielmechaniken
- je weiter der Spieler kommt, desto penetranter wird das Monster verfolgen -> Monster AI überarbeiten

### Woche 7-8 (KW23/24):
- potenzielles Ende oder ein „coming soon“
- Playtest vorbereiten -> 2. Release
- wenn das Monster einen tötet, gibt es eine „Death Animation“
- der Spieler kann das Spiel speichern oder es gibt automatische Speicherpunkte
- das Spiel hat einen Anfang (siehe Story)
- der Spieler hat eigene Dialoge (siehe Story)
- weitere Lichteffekte implementieren, für die Atmosphäre 
- Interactable GameObjects grafisch hervorheben: Outline
- Beim „Looting“ ein +1 Batterie, +1Schokoriegel etc.
- Einbindung der Musik und Soundeffekte in das Spiel
- Durchführung von Tests und Fehlerbehebung 

---
## 3.	Ziel (ca. 1 Monat):

### Woche 9-10 (KW 25/26):
- der Spieler kann das Spiel speichern, oder es gibt Speicherpunkte
- die Map ist vollständig designt
- der Spieler kann das Spiel fertig spielen (aus dem Gebäude fliehen)
- die Story wird klar durch das Finden der Zettel
- Monster Animationen
    -> Laufanimation
    -> Drehen
    -> Greifen
    -> Schlagen
    -> Zunge
    -> etc. 

### Woche 11-12 (KW 27/28):
- Vorbereitung Abschlusspräsentation: 3. Release
- Optimierung des Spiels
- Finale Tests und Bug Fixes
- „Veröffentlichung des Spiels“

---
## 4.	Wunschziel:
- das Ende ist vollständig „animiert“ 
- Dialoge sind eingesprochen
- der Außenbereich der Map ist implementiert und begehbar
- eventuell Hinweise implementieren, falls der Spieler nicht weiterkommt
- Animation des Batteriewechsels
- Eastereggs 