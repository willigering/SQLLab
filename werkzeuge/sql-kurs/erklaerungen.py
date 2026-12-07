# Ausführliche Lektionstexte aus erklaerungen/*.md.
# Aufbau je Lektion:  "=== l01", optional "titel:", "intro:", "note:", dann "---" und der Text.
# ```sql-run [datenbank]    Anweisungen auf einer frischen Datenbank; das Ergebnis wird durch echtes Ausführen erzeugt.
# ```sql-fehler [datenbank] wird absichtlich abgelehnt; angezeigt wird die echte Meldung von SQLite.
# ```muster                 Bauplan mit Platzhaltern (wird nicht ausgeführt).
import glob
import os
import re

HIER = os.path.dirname(os.path.abspath(__file__))


def zelle(v):
    return "NULL" if v is None else str(v).replace("|", "\\|")


def ergebnis(spalten, zeilen, kurz):
    if not spalten:
        return ["```ausgabe", kurz, "```"]
    t = ["**Ergebnis** (" + kurz + "):", "", "| " + " | ".join(spalten) + " |", "|" + "---|" * len(spalten)]
    t += ["| " + " | ".join(zelle(v) for v in z) + " |" for z in zeilen]
    return t + [""]


def verarbeiten(lid, text, datenbank, lauf, fehler):
    zeilen = text.split("\n")
    raus, i, n = [], 0, 0
    while i < len(zeilen):
        z = zeilen[i]
        if not z.startswith("```"):
            raus.append(z)
            i += 1
            continue
        teile = z[3:].split()
        art = teile[0] if teile else ""
        j = i + 1
        while j < len(zeilen) and not zeilen[j].startswith("```"):
            j += 1
        if j >= len(zeilen):
            fehler.append(f"{lid}: Block ohne Ende")
            break
        code = "\n".join(zeilen[i + 1:j])
        i = j + 1
        n += 1
        raus += ["```" + art, *code.split("\n"), "```"]
        if art not in ("sql-run", "sql-fehler"):
            continue
        db = teile[1] if len(teile) > 1 else datenbank
        ok, spalten, reihen, _, kurz, err = lauf(db, code)
        if art == "sql-run":
            if not ok:
                fehler.append(f"{lid} Block {n} scheitert: {err}")
            else:
                if len(reihen) > 20:
                    fehler.append(f"{lid} Block {n}: {len(reihen)} Zeilen sind zu viel für den Text")
                raus += ergebnis(spalten, reihen, kurz)
        else:
            if ok:
                fehler.append(f"{lid} Block {n} sollte abgelehnt werden")
            raus += ["```fehler", err, "```"]
    return "\n".join(raus).strip("\n")


def anwenden(lektionen, lauf):
    fehler, gefunden = [], set()
    nach_id = {l["id"]: l for l in lektionen}
    for pfad in sorted(glob.glob(os.path.join(HIER, "erklaerungen", "*.md"))):
        with open(pfad, encoding="utf-8") as f:
            inhalt = f.read()
        for teil in re.split(r"^=== ", inhalt, flags=re.M)[1:]:
            lid, rest = teil.split("\n", 1)
            lid = lid.strip()
            kopf, text = "", rest
            if rest.startswith("---\n"):
                text = rest[4:]
            elif "\n---\n" in rest:
                kopf, text = rest.split("\n---\n", 1)
            l = nach_id[lid]
            for z in kopf.split("\n"):
                if z.strip():
                    schluessel, wert = z.split(":", 1)
                    l[{"titel": "title", "intro": "intro", "note": "note"}[schluessel]] = wert.strip()
            l["explanation"] = verarbeiten(lid, text, l["database"], lauf, fehler)
            gefunden.add(lid)
    return fehler, [l for l in nach_id if l not in gefunden]
