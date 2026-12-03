# Text-Review 1.10.0 – englische Quelltexte

Zum Bearbeiten: nur den Text **innerhalb** der ``` -Blöcke ändern. Überschrift (Key) und Blöcke stehen lassen, damit ich die
Datei danach automatisch einlesen und prüfen kann. Platzhalter {0}, {1} … müssen erhalten bleiben. Danach leite ich die
deutschen Texte davon ab.

**Regeln**
1. Blöcke (durch Leerzeile getrennt): **Frage** → **was passiert / was bleibt** → **Folge** → **wohin + rückgängig**.
2. Pro Zeile eine Aussage. Feste Umbrüche nur zwischen Aussagen, nie mitten im Satz. Die Breite regelt das Fenster.
3. Ausnahme: Dateinamen und Pfade stehen allein auf einer Zeile.

---

## AVO_MOD_MP106 – Rückfrage Realistic values, Schwierigkeit mittel
```
Apply realistic values (difficulty: moderate)?

Road vehicles get a realistic maximum speed only.
Rail, ships and planes also get realistic acceleration and braking.
Capacity, colors and spawning stay unchanged.

In a test city with 150,000 citizens, traffic flow fell by about 5 percentage points.

The result is written to slot 1 (Standard).
'Default Values' and 'Reset All' restore the game's values.
```

## AVO_MOD_MP115 – Rückfrage Realistic values, Schwierigkeit hoch
```
Apply realistic values (difficulty: high)?

All vehicles get realistic speed, acceleration, braking and turning.
Capacity, colors and spawning stay unchanged.

Road vehicles brake earlier and block junctions longer.
In a test city with 150,000 citizens, traffic flow fell by about 10 percentage points.

The result is written to slot 1 (Standard).
'Default Values' and 'Reset All' restore the game's values.
```

## AVO_MOD_MP132 – Rückfrage Presets eines Mods laden
```
Load the vehicle presets of {0}?
Version {1}, created {2}, author: {3}

Exactly the values of the mod maintainer are taken over: maximum speed, acceleration, braking, turning, springs, dampers, lean and nod.
Capacity, colors and spawning stay unchanged.

Your own changes to these values are overwritten.

The result is written to slot 1 (Standard).
'Default Values' and 'Reset All' restore the game's values.
```

## AVO_MOD_MP96 – Rückfrage Speicherplatz laden
```
Load slot {0} '{1}'?

The vehicle settings of this game and slot 1 (Standard) are overwritten and become the new standard.
Slot {0} itself stays unchanged.
```

## AVO_MOD_MP80 – Hinweis altes No Big Truck
```
You are using an older version of No Big Truck. It may still work, but this is not guaranteed.

No Big Truck Revisited is the updated version for the current game and also works with AVO's "Large Vehicle" option.

To switch, unsubscribe from the older version and subscribe to No Big Truck Revisited.
'Open in Steam Workshop' below takes you straight there.
```

## AVO_MOD_MP99 – Meldung fehlende Fahrzeuge beim Laden
```
{0} of {1} vehicles in this file do not exist in your game, e.g. assets that are not subscribed.

Their settings were skipped.
```

## AVO_MOD_MP102 – Tooltip „Open folder“
```
Opens the folder where AVO stores your vehicle settings.
Got a file from someone else? Rename it to one of these names and put it in this folder – it then shows up as slot 2 to 5:

AdvancedVehicleOptions_VehicleData_2.xml … _5.xml
```

---

## Optional – Keys aus master (Übersetzungen werden in P6 ohnehin neu gemacht)

## AVO_MOD_MP58 – Rückfrage Reset All
```
Reset all vehicles to the game's values?

All your changes to the vehicles are removed.

With autosave on, slot 1 (Standard) is overwritten too.
```

## AVO_MOD_MP63 – Rückfrage Slot 1 laden
```
Load the saved vehicle configuration?

It replaces the current settings of all vehicles.
```

## AVO_MOD_OP52 – Hinweis Fahrzeugklasse leer (Bürger)
```
No vehicle of this vehicle class is enabled anymore.

Citizens and tourists who would use it walk or take public transport instead.

A missing vehicle class can lead to unpredictable behavior in the simulation.
We recommend keeping at least one vehicle of this class enabled or subscribing to a replacement asset.
```

## AVO_MOD_OP53 – Hinweis Fahrzeugklasse leer (Dienste)
```
No vehicle of this vehicle class is enabled anymore.

Buildings and services that need it cannot send out vehicles of this type.

A missing vehicle class can lead to unpredictable behavior in the simulation.
We recommend keeping at least one vehicle of this class enabled or subscribing to a replacement asset.
```

---

# Deutsch (de-DE) – zum Prüfen

Abgeleitet aus den englischen Texten oben, gleiche Blöcke und Zeilen. Wieder nur innerhalb der Blöcke ändern.

## de-DE AVO_MOD_MP106
```
Realistische Werte übernehmen (Schwierigkeit: mittel)?

Straßenfahrzeuge bekommen nur ein realistisches Höchsttempo.
Schiene, Schiff und Flugzeug bekommen zusätzlich realistische Beschleunigung und Bremsen.
Kapazität, Farben und Erscheinen bleiben unverändert.

In einer Test-Stadt mit 150.000 Einwohnern sank der Verkehrsfluss um rund 5 Prozentpunkte.

Das Ergebnis wird in Speicherplatz 1 (Standard) geschrieben.
„Standardwerte“ und „Reset“ stellen die Werte des Spiels wieder her.
```

## de-DE AVO_MOD_MP115
```
Realistische Werte übernehmen (Schwierigkeit: hoch)?

Alle Fahrzeuge bekommen realistisches Tempo, Beschleunigung, Bremsen und Kurvenverhalten.
Kapazität, Farben und Erscheinen bleiben unverändert.

Straßenfahrzeuge bremsen früher und blockieren Kreuzungen länger.
In einer Test-Stadt mit 150.000 Einwohnern sank der Verkehrsfluss um rund 10 Prozentpunkte.

Das Ergebnis wird in Speicherplatz 1 (Standard) geschrieben.
„Standardwerte“ und „Reset“ stellen die Werte des Spiels wieder her.
```

## de-DE AVO_MOD_MP132
```
Fahrzeug-Presets von {0} laden?
Version {1}, erstellt {2}, Autor: {3}

Übernommen werden genau die Werte des Mod-Autors: Höchstgeschwindigkeit, Beschleunigung, Bremsen, Kurvenverhalten, Federung, Dämpfung, Neigen und Nicken.
Kapazität, Farben und Erscheinen bleiben unverändert.

Deine eigenen Änderungen an diesen Werten werden überschrieben.

Das Ergebnis wird in Speicherplatz 1 (Standard) geschrieben.
„Standardwerte“ und „Reset“ stellen die Werte des Spiels wieder her.
```

## de-DE AVO_MOD_MP96
```
Speicherplatz {0} „{1}“ laden?

Die Fahrzeugeinstellungen dieses Spiels und Speicherplatz 1 (Standard) werden überschrieben und sind ab jetzt der neue Standard.
Speicherplatz {0} selbst bleibt unverändert.
```

## de-DE AVO_MOD_MP80
```
Du verwendest eine ältere Version von No Big Truck. Sie kann noch funktionieren, das ist aber nicht garantiert.

No Big Truck Revisited ist die aktualisierte Version für das aktuelle Spiel und arbeitet auch mit der AVO-Option „Großes Fahrzeug“.

Zum Wechseln die ältere Version deabonnieren und No Big Truck Revisited abonnieren.
„Im Steam Workshop öffnen“ unten bringt dich direkt hin.
```

## de-DE AVO_MOD_MP99
```
{0} von {1} Fahrzeugen aus dieser Datei gibt es in deinem Spiel nicht, z. B. nicht abonnierte Assets.

Ihre Einstellungen wurden übersprungen.
```

## de-DE AVO_MOD_MP102
```
Öffnet den Ordner, in dem AVO deine Fahrzeug-Einstellungen speichert.
Du hast eine Datei von jemand anderem? Benenne sie in einen dieser Namen um und lege sie in diesen Ordner – dann erscheint sie als Speicherplatz 2 bis 5:

AdvancedVehicleOptions_VehicleData_2.xml … _5.xml
```

## de-DE AVO_MOD_MP58
```
Alle Fahrzeuge auf die Werte des Spiels zurücksetzen?

Alle deine Änderungen an den Fahrzeugen werden entfernt.

Bei aktivem Autosave wird auch Speicherplatz 1 (Standard) überschrieben.
```

## de-DE AVO_MOD_MP63
```
Gespeicherte Fahrzeugkonfiguration laden?

Sie ersetzt die aktuellen Einstellungen aller Fahrzeuge.
```

## de-DE AVO_MOD_OP52
```
Für diese Fahrzeugklasse ist kein Fahrzeug mehr aktiviert.

Bürger und Touristen, die es nutzen würden, gehen stattdessen zu Fuß oder fahren mit dem ÖPNV.

Fehlende Fahrzeugklassen können zu unvorhersehbarem Verhalten in der Simulation führen.
Es wird empfohlen, mindestens ein Fahrzeug dieser Klasse aktiv zu lassen oder ein Ersatz-Asset zu abonnieren.
```

## de-DE AVO_MOD_OP53
```
Für diese Fahrzeugklasse ist kein Fahrzeug mehr aktiviert.

Gebäude und Dienste, die es benötigen, können keine Fahrzeuge dieses Typs mehr losschicken.

Fehlende Fahrzeugklassen können zu unvorhersehbarem Verhalten in der Simulation führen.
Es wird empfohlen, mindestens ein Fahrzeug dieser Klasse aktiv zu lassen oder ein Ersatz-Asset zu abonnieren.
```
