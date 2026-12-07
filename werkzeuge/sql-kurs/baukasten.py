# SQLLab – Bausteine für den Kursgenerator.
# Erwartete Zeilen werden nicht von Hand getippt. kurs.py führt die Musterlösung mit SQLite aus.
import textwrap

STARTCODE = "-- Schreib hier deine Abfrage\n"


def c(code):
    return textwrap.dedent(code).strip("\n") + "\n"


def block(text):
    return "```ausgabe\n" + text.strip("\n") + "\n```"


def Q(frage, optionen, richtig, erklaerung):
    return {"question": frage, "options": list(optionen), "correct": richtig, "explanation": erklaerung}


def T(setup, probe="", error=False):
    """Ein weiterer Testdatensatz. setup beginnt mit dem Namen der Beispieldatenbank."""
    return {"setup": setup, "probe": probe, "error": error}


def A(titel, text, loesung, tipp, setup, probe="", alt=(), falsch=(), thema="", extra=()):
    """Eine Aufgabe.

    setup:   "schule" oder "schule\\nUPDATE …" – die Daten, die der Lernende nicht sieht.
    probe:   SQL nach der Nutzer-Anweisung. Dessen Ergebnis zählt (für INSERT, UPDATE, CREATE).
    extra:   weitere T(...) mit anderen Daten. Pflicht, wenn das Ergebnis nur eine Zeile hat.
    alt:     andere richtige Lösungen.
    falsch:  typische Fehler, die durchfallen müssen.
    text:    nur das Ziel. Keine SQL-Wörter, kein Lösungsweg. Die Ergebnistabelle hängt kurs.py an.
    """
    tests = [T(setup, probe)] + list(extra)
    return {
        "title": titel, "task": text, "solution": loesung if loesung.endswith("\n") else loesung + "\n",
        "hint": tipp, "requirements": [], "alternatives": list(alt), "wrong": list(falsch),
        "topic": thema, "_tests": tests,
    }


def lektion(id, titel, stufe, intro, erklaerung, beispiel, hinweis, quiz, aufgaben, datenbank):
    for i, a in enumerate(aufgaben, 1):
        a["id"] = f"{id}a{i}"
    return {
        "id": id, "title": titel, "stage": stufe, "intro": intro,
        "explanation": erklaerung.strip("\n"), "example": beispiel if beispiel.endswith("\n") else beispiel + "\n",
        "exampleInput": [], "note": hinweis, "quiz": quiz, "exercises": aufgaben,
        "database": datenbank,
    }


def begriff(wort, erklaerung, beispiel=""):
    return {"term": wort, "explanation": erklaerung, "example": beispiel}
