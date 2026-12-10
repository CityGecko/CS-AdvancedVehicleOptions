# Text-Prüfung 1.11.0 (10.12.2026)

Alle 312 Texte in 23 Sprachen gegen en-EN geprüft, nach den Regeln, die Crowdins QA ungefähr anwendet:
Platzhalter, Leerzeichen am Anfang/Ende, Zeilenzahl, Satzzeichen am Ende, doppelte Leerzeichen, Klammern,
unverändert englische Texte. Crowdins Rechtschreibprüfung lässt sich nicht nachbauen.

## Korrigiert

| Sprache | Keys | Fehler |
|---|---|---|
| fr-FR | CAPA, VO07, OP43 | Leerzeichen am Ende fehlte („Taille standard :Petit“) |
| ko-KR | CAPA, AV01, OP05, OP06, OP08, OP15, OP28, OP37, OP43, VO01–VO16 | Leerzeichen am Ende fehlte (Wert oder Name klebte am Label) |
| ko-KR, tr-TR | OP03, OP04 (ko auch OP42) | Leerzeichen am Anfang fehlte (Warnung klebte am Text davor) |
| tr-TR | OP37 | war englisch („Global Actions for: “) |
| es-ES | AVO_OPT_SYNC_TT | war englisch |
| ja-JP | CAT33 | überflüssiges „。“ hinter dem Kategorienamen |

## Kein Fehler (in Crowdin mit „Ignore“ wegklicken)

- zh-CN, zh-TW: Labels enden auf „：“ ohne Leerzeichen; Warnungen ohne Leerzeichen am Anfang (Chinesisch hat keine Wortabstände).
- ja-JP: kein Punkt am Satzende (übliche Schreibweise), „警告！“.
- Gleiche Wörter wie Englisch: Metro, Monorail, Standard, Vanilla, Workshop, Import/Export, Support, Version, General,
  Natural, Police/Prison (fr), (Original).
- Abkürzungen mit Punkt beim Filter-Knopf (cs, pl, ru, uk: „zap.“, „wł.“, „вкл.“ …).
- AVO_DESC endet mit Klammer statt Punkt (ja, ko, zh-TW).
- Rechtschreibung „diese Mod“ (de): „die Mod“ ist gebräuchlich.

## Bewusst gelassen

- Zeilenzahl weicht bei 87 älteren Texten ab (vor 1.11.0; meist Tooltips mit anderen Umbrüchen, zh-CN/tr-TR oft eine Zeile).
  Im AVO-Fenster bricht TooltipPlacement lange Tooltips selbst um, Checkbox-Texte werden zu einer Zeile zusammengezogen.
  Nur die Tooltips in den Mod-Optionen bricht das Spiel nicht um; dort können einzelne Zeilen breit werden.
