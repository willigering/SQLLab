# SQLLab – Kursgenerator.
# Aufruf: python kurs.py
# Schreibt src/SQLLab.Engine/Inhalte/Lektionen.json und FreieAufgaben.json.
# Die erwarteten Zeilen kommen aus einem echten SQLite-Lauf der Musterlösung.
import json
import os
import re
import sqlite3
import sys

HIER = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HIER)
DATEN = os.path.normpath(os.path.join(HIER, "..", "..", "src", "SQLLab.Engine", "Daten"))
AUSGABE = os.path.normpath(os.path.join(HIER, "..", "..", "src", "SQLLab.Engine", "Inhalte"))

from baukasten import STARTCODE, T, block  # noqa: E402
import stufe1, stufe2, stufe3, stufe4, stufe5, stufe6, typen, erklaerungen, freie  # noqa: E402,E401

STAGES = [
    {"number": 1, "title": "Grundlagen"},
    {"number": 2, "title": "Zusammenfassen"},
    {"number": 3, "title": "Verbinden"},
    {"number": 4, "title": "Ändern"},
    {"number": 5, "title": "Projekte"},
    {"number": 6, "title": "Fachinformatik"},
]
ALLE = {l["id"]: l for l in stufe1.LESSONS + stufe2.LESSONS + stufe3.LESSONS + stufe4.LESSONS + stufe5.LESSONS + stufe6.LESSONS + typen.LESSONS}
# Reihenfolge des Lernpfads. Die IDs bleiben unverändert, damit gespeicherte Lernstände passen.
REIHENFOLGE = [f"l{i:02d}" for i in range(1, 6)] + ["l33"] + [f"l{i:02d}" for i in range(6, 33)]
LESSONS = [ALLE[i] for i in REIHENFOLGE]
GLOSSARY = stufe1.GLOSSARY + stufe2.GLOSSARY + stufe3.GLOSSARY + stufe4.GLOSSARY + stufe5.GLOSSARY + stufe6.GLOSSARY + typen.GLOSSARY

VERRAETER = [
    ("SELECT", r"\bSELECT\b"), ("FROM", r"\bFROM\b"), ("WHERE", r"\bWHERE\b"),
    ("JOIN", r"\bJOIN\b"), ("GROUP", r"\bGROUP\b"), ("HAVING", r"\bHAVING\b"),
    ("ORDER BY", r"\bORDER\s+BY\b"), ("DISTINCT", r"\bDISTINCT\b"), ("LIMIT", r"\bLIMIT\b"),
    ("INSERT", r"\bINSERT\b"), ("UPDATE", r"\bUPDATE\b"), ("DELETE", r"\bDELETE\b"),
    ("CREATE", r"\bCREATE\b"), ("ALTER", r"\bALTER\b"), ("DROP", r"\bDROP\b"),
    ("UNION", r"\bUNION\b"), ("EXISTS", r"\bEXISTS\b"), ("BETWEEN", r"\bBETWEEN\b"),
    ("LIKE", r"\bLIKE\b"), ("COUNT", r"\bCOUNT\b"), ("SUM", r"\bSUM\b"), ("AVG", r"\bAVG\b"),
    ("NULL", r"\bNULL\b"), ("PRIMARY", r"\bPRIMARY\b"), ("FOREIGN", r"\bFOREIGN\b"),
    ("WITH", r"\bWITH\b"), ("OVER", r"\bOVER\b"), ("PARTITION", r"\bPARTITION\b"),
]


def datei(name):
    with open(os.path.join(DATEN, name + ".sql"), encoding="utf-8") as f:
        return f.read()


def aufloesen(setup):
    text = (setup or "").replace("\r\n", "\n")
    if not text.strip():
        return ""
    zeilen = text.split("\n", 1)
    kopf = zeilen[0].strip()
    if os.path.exists(os.path.join(DATEN, kopf + ".sql")):
        rest = zeilen[1] if len(zeilen) > 1 else ""
        return datei(kopf) + (("\n" + rest) if rest else "")
    return text


def nackt(sql):
    """Kommentare und Texte durch Leerzeichen ersetzen."""
    aus = []
    i, n = 0, len(sql)
    while i < n:
        c = sql[i]
        if c == "-" and i + 1 < n and sql[i + 1] == "-":
            while i < n and sql[i] != "\n":
                aus.append(" ")
                i += 1
            continue
        if c == "/" and i + 1 < n and sql[i + 1] == "*":
            aus.append("  ")
            i += 2
            while i < n and not (sql[i] == "*" and i + 1 < n and sql[i + 1] == "/"):
                aus.append("\n" if sql[i] == "\n" else " ")
                i += 1
            if i < n:
                aus.append("  ")
                i += 2
            continue
        if c in "'\"":
            aus.append(" ")
            i += 1
            while i < n:
                if sql[i] == c and i + 1 < n and sql[i + 1] == c:
                    aus.append("  ")
                    i += 2
                    continue
                if sql[i] == c:
                    aus.append(" ")
                    i += 1
                    break
                aus.append("\n" if sql[i] == "\n" else " ")
                i += 1
            continue
        aus.append(c)
        i += 1
    return "".join(aus)


def hat_order(sql):
    return re.search(r"\border\s+by\b", nackt(sql), re.I) is not None


def zelle(v):
    if v is None:
        return None
    if isinstance(v, bool):
        return "1" if v else "0"
    if isinstance(v, int):
        return str(v)
    if isinstance(v, float):
        if v == v and abs(v) < 1e15 and abs(v - round(v)) < 1e-9:
            return str(int(round(v)))
        return format(v, ".15g")
    if isinstance(v, bytes):
        return v.hex().upper()
    return str(v)


def lauf(setup, sql, probe=""):
    conn = sqlite3.connect(":memory:")
    # Autocommit, damit BEGIN, COMMIT und ROLLBACK in den Lösungen wirklich steuern.
    conn.isolation_level = None
    conn.execute("PRAGMA foreign_keys = ON")
    try:
        conn.executescript(aufloesen(setup))
        cur = None
        kurz = "Ausgeführt."
        for roh in [a.strip() for a in sql.split(";") if a.strip()]:
            # split(";") ist hier nur für die Generator-Kontrolle grob genug: Lösungen enthalten kein Semikolon im Text.
            # Kommentarzeilen am Anfang gehören zur Anweisung und dürfen sie nicht verschlucken.
            anweisung = "\n".join(z for z in roh.splitlines() if not z.strip().startswith("--"))
            if not anweisung.strip():
                continue
            cur = conn.execute(anweisung)
            if cur.description is None:
                art = anweisung.strip().split()[0].upper() if anweisung.strip() else ""
                n = conn.execute("SELECT changes()").fetchone()[0]
                kurz = { "INSERT": "1 Zeile eingefügt." if n == 1 else f"{n} Zeilen eingefügt.",
                         "UPDATE": "1 Zeile geändert." if n == 1 else f"{n} Zeilen geändert.",
                         "DELETE": "1 Zeile gelöscht." if n == 1 else f"{n} Zeilen gelöscht.",
                         "CREATE": "Angelegt.", "DROP": "Entfernt.", "ALTER": "Tabelle geändert." }.get(art, "Ausgeführt.")
        if probe.strip():
            cur = None
            for anweisung in [a.strip() for a in probe.split(";") if a.strip()]:
                cur = conn.execute(anweisung)
            sql_fuer_ordnung = probe
        else:
            sql_fuer_ordnung = sql
        if cur is None or cur.description is None:
            return True, [], [], False, kurz, ""
        spalten = [d[0] for d in cur.description]
        zeilen = [[zelle(x) for x in row] for row in cur.fetchall()]
        return True, spalten, zeilen, hat_order(sql_fuer_ordnung), ( "1 Zeile" if len(zeilen) == 1 else f"{len(zeilen)} Zeilen"), ""
    except sqlite3.Error as e:
        return False, [], [], False, "", str(e)
    finally:
        conn.close()


def tabelle_text(spalten, zeilen, kurz):
    if not spalten:
        return kurz
    breite = [len(s) for s in spalten]
    def anzeige(v):
        return "NULL" if v is None else str(v)
    for z in zeilen:
        for i, v in enumerate(z):
            breite[i] = max(breite[i], len(anzeige(v)))
    def zeile(werte):
        return " | ".join(anzeige(v).ljust(breite[i]) for i, v in enumerate(werte)).rstrip()
    linien = ["-" * max(b, 1) for b in breite]
    text = zeile(spalten) + "\n" + "-+-".join(linien) + "\n" + "\n".join(zeile(z) for z in zeilen)
    if kurz:
        text += "\n\n" + kurz
    return text.rstrip("\n")


def schluessel(zeilen):
    return sorted("\x1f".join("\x00" if v is None else "\x01" + v for v in z) for z in zeilen)


def gleich(a_sp, a_ze, b_sp, b_ze, geordnet):
    if [s.lower() for s in a_sp] != [s.lower() for s in b_sp]:
        return False
    if geordnet:
        return a_ze == b_ze
    return schluessel(a_ze) == schluessel(b_ze)


def pruefe_text(text, wo, fehler):
    roh = re.sub(r"```[\s\S]*?```", "", text or "")
    for name, muster in VERRAETER:
        if re.search(muster, roh, re.I):
            fehler.append(f"{wo}: „{name}“ im Text")


def zitat(name):
    return '"' + str(name).replace('"', '""') + '"'


def literal(wert):
    if wert is None:
        return "NULL"
    if isinstance(wert, bool):
        return "1" if wert else "0"
    if isinstance(wert, int):
        return str(wert)
    if isinstance(wert, float):
        return format(wert, ".15g")
    if isinstance(wert, bytes):
        return "X'" + wert.hex() + "'"
    return "'" + str(wert).replace("'", "''") + "'"


def tabellen_info(conn):
    namen = [r[0] for r in conn.execute(
        "SELECT name FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%' ORDER BY name")]
    info = {}
    for name in namen:
        info[name] = {
            "cols": conn.execute(f"PRAGMA table_info({zitat(name)})").fetchall(),
            "fks": conn.execute(f"PRAGMA foreign_key_list({zitat(name)})").fetchall(),
        }
    return info


def eltern_zuerst(info):
    deps = {n: set() for n in info}
    for name, meta in info.items():
        for fk in meta["fks"]:
            eltern = fk[2]
            if eltern in deps and eltern != name:
                deps[name].add(eltern)
    fertig, offen = [], set(info)
    while offen:
        frei = sorted(n for n in offen if deps[n] <= set(fertig))
        if not frei:
            frei = [sorted(offen)[0]]
        for name in frei:
            fertig.append(name)
            offen.remove(name)
    return fertig


def insert_zusatz(conn, info, reihe, kennung, text_aendern):
    teile = []
    for name in reihe:
        cols = info[name]["cols"]
        if not cols:
            continue
        row = conn.execute(f"SELECT * FROM {zitat(name)} LIMIT 1").fetchone()
        werte = list(row) if row is not None else [None] * len(cols)
        for cid, cname, typ, notnull, _dflt, pk in cols:
            typu = (typ or "").upper()
            if pk:
                if row is None or "INT" in typu or typu == "":
                    mx = conn.execute(f"SELECT COALESCE(MAX({zitat(cname)}), 0) FROM {zitat(name)}").fetchone()[0]
                    try:
                        werte[cid] = int(mx) + kennung
                    except (TypeError, ValueError):
                        werte[cid] = f"{werte[cid] or 'Z'}{kennung}"
                else:
                    werte[cid] = f"{werte[cid]} {kennung}"
            elif text_aendern and any(art in typu for art in ("CHAR", "TEXT", "CLOB")):
                if werte[cid] is None and notnull:
                    werte[cid] = f"Zusatz{kennung}"
                elif werte[cid] is not None:
                    werte[cid] = str(werte[cid]) + " Zusatz"
            elif werte[cid] is None and notnull:
                werte[cid] = 0 if "INT" in typu or "REAL" in typu or "FLOA" in typu or "DOUB" in typu else f"Zusatz{kennung}"
        spalten = ", ".join(zitat(c[1]) for c in cols)
        literale = ", ".join(literal(v) for v in werte)
        teile.append(f"INSERT INTO {zitat(name)} ({spalten}) VALUES ({literale});")
    return "\n".join(teile)


def sql_leer(reihe):
    teile = ["PRAGMA foreign_keys = OFF;"]
    teile.extend(f"DELETE FROM {zitat(name)};" for name in reversed(reihe))
    teile.append("PRAGMA foreign_keys = ON;")
    return "\n".join(teile)


def sql_eine_weg(reihe):
    teile = ["PRAGMA foreign_keys = OFF;"]
    teile.extend(
        f"DELETE FROM {zitat(name)} WHERE rowid = (SELECT MAX(rowid) FROM {zitat(name)});"
        for name in reversed(reihe))
    teile.append("PRAGMA foreign_keys = ON;")
    return "\n".join(teile)


def sql_nulls(conn, info, reihe):
    teile = []
    for name in reihe:
        if conn.execute(f"SELECT 1 FROM {zitat(name)} LIMIT 1").fetchone() is None:
            continue
        ziel = [c for c in info[name]["cols"] if not c[5] and not c[3]]
        if not ziel:
            continue
        sets = ", ".join(f"{zitat(c[1])} = NULL" for c in ziel)
        teile.append(
            f"UPDATE {zitat(name)} SET {sets} WHERE rowid = (SELECT rowid FROM {zitat(name)} LIMIT 1);")
    return "\n".join(teile)


def sql_grenze(info, reihe, wert):
    teile = []
    for name in reihe:
        fk = {f[3] for f in info[name]["fks"]}
        nums = [c for c in info[name]["cols"] if not c[5] and c[1] not in fk and "INT" in (c[2] or "").upper()]
        if not nums:
            continue
        sets = ", ".join(f"{zitat(c[1])} = {int(wert)}" for c in nums)
        teile.append(
            f"UPDATE {zitat(name)} SET {sets} WHERE rowid = (SELECT rowid FROM {zitat(name)} LIMIT 1);")
    return "\n".join(teile)


def sql_fk_null(info, reihe):
    teile = []
    for name in reihe:
        spalten = {c[1]: c for c in info[name]["cols"]}
        ziel = []
        for fk in info[name]["fks"]:
            col = spalten.get(fk[3])
            if col is not None and not col[3] and fk[3] not in ziel:
                ziel.append(fk[3])
        if not ziel:
            continue
        sets = ", ".join(f"{zitat(n)} = NULL" for n in ziel)
        teile.append(
            f"UPDATE {zitat(name)} SET {sets} WHERE rowid = (SELECT rowid FROM {zitat(name)} LIMIT 1);")
    return "\n".join(teile)


def sql_leertext(info, reihe):
    teile = []
    for name in reihe:
        cols = [c for c in info[name]["cols"]
                if not c[5] and any(art in (c[2] or "").upper() for art in ("CHAR", "TEXT", "CLOB"))]
        if not cols:
            continue
        sets = ", ".join(f"{zitat(c[1])} = ''" for c in cols)
        teile.append(
            f"UPDATE {zitat(name)} SET {sets} WHERE rowid = (SELECT rowid FROM {zitat(name)} LIMIT 1);")
    return "\n".join(teile)


def kandidaten(setup):
    conn = sqlite3.connect(":memory:")
    conn.execute("PRAGMA foreign_keys = ON")
    try:
        conn.executescript(aufloesen(setup))
        info = tabellen_info(conn)
        if not info:
            return []
        reihe = eltern_zuerst(info)
        liste = [
            sql_leer(reihe),
            insert_zusatz(conn, info, reihe, 1, True),
            sql_eine_weg(reihe),
            sql_nulls(conn, info, reihe),
            sql_grenze(info, reihe, -1),
            sql_grenze(info, reihe, 0),
            insert_zusatz(conn, info, reihe, 1, False),
            sql_fk_null(info, reihe),
            insert_zusatz(conn, info, reihe, 2, True),
            sql_leertext(info, reihe),
        ]
        return [sql for sql in liste if sql.strip()]
    except sqlite3.Error:
        return []
    finally:
        conn.close()


def weitere_daten(aufgabe):
    """Ergänzt bis zu drei unterschiedliche Datenlagen.

    Eine Lage zählt nur, wenn die Musterlösung und jede bereits akzeptierte Alternative
    dasselbe Ergebnis liefern. So bleiben gleichwertige Formulierungen gültig, und eine
    fest eingetragene Ergebnisliste fällt durch.
    """
    tests = aufgabe.get("_tests") or []
    erfolgreiche = [t for t in tests if not t.get("error")]
    if len(erfolgreiche) >= 3 or not erfolgreiche:
        return
    basis = erfolgreiche[0]
    probe = basis.get("probe") or ""
    vorhandene = []
    for t in erfolgreiche:
        probe_t = t.get("probe") or ""
        ok_t, sp_t, ze_t, _, _, _ = lauf(t["setup"], aufgabe["solution"], probe_t)
        if ok_t:
            vorhandene.append((sp_t, ze_t))
    if not vorhandene:
        return
    geordnet = hat_order(probe if probe.strip() else aufgabe["solution"])
    for sql in kandidaten(basis["setup"]):
        if len([t for t in tests if not t.get("error")]) >= 3:
            break
        setup = basis["setup"].rstrip() + "\n" + sql
        ok2, sp2, ze2, _, _, _ = lauf(setup, aufgabe["solution"], probe)
        if not ok2:
            continue
        if any(gleich(alt_sp, alt_ze, sp2, ze2, False) for alt_sp, alt_ze in vorhandene):
            continue
        if any(not alternativ_passt(setup, probe, sp2, ze2, code, geordnet) for code in aufgabe.get("alternatives") or []):
            continue
        tests.append(T(setup, probe))
        vorhandene.append((sp2, ze2))


def alternativ_passt(setup, probe, sp, ze, code, geordnet):
    ok, sp2, ze2, _, _, _ = lauf(setup, code, probe)
    return ok and gleich(sp, ze, sp2, ze2, geordnet)


def scan_literale(sql):
    """Zeichenketten und ganze Zahlen außerhalb von Kommentaren und Texten."""
    strings, ints = [], []
    i, n = 0, len(sql)
    while i < n:
        c = sql[i]
        if c == "-" and i + 1 < n and sql[i + 1] == "-":
            while i < n and sql[i] != "\n":
                i += 1
            continue
        if c == "/" and i + 1 < n and sql[i + 1] == "*":
            i += 2
            while i < n and not (sql[i] == "*" and i + 1 < n and sql[i + 1] == "/"):
                i += 1
            if i < n:
                i += 2
            continue
        if c == "'":
            start = i
            i += 1
            while i < n:
                if sql[i] == "'" and i + 1 < n and sql[i + 1] == "'":
                    i += 2
                    continue
                if sql[i] == "'":
                    strings.append((start, i + 1))
                    i += 1
                    break
                i += 1
            continue
        if c == '"':
            i += 1
            while i < n:
                if sql[i] == '"' and i + 1 < n and sql[i + 1] == '"':
                    i += 2
                    continue
                if sql[i] == '"':
                    i += 1
                    break
                i += 1
            continue
        if c.isdigit() and (i == 0 or not (sql[i - 1].isalnum() or sql[i - 1] == "_")):
            start = i
            while i < n and sql[i].isdigit():
                i += 1
            if i < n and (sql[i].isalpha() or sql[i] in "._"):
                continue
            ints.append((start, i, int(sql[start:i])))
            continue
        i += 1
    return strings, ints


def probe_varianten(probe):
    """Andere Prüfabfragen: ein Text bekommt ein x, eine Zahl einen Aufschlag.

    Die Nutzerlösung bleibt dieselbe. Nur die Prüfung danach sieht andere Werte.
    """
    strings, ints = scan_literale(probe)
    varianten = []
    gesehen = set()

    def dazu(text):
        if text and text != probe and text not in gesehen:
            gesehen.add(text)
            varianten.append(text)

    for start, ende in strings[:4]:
        dazu(probe[:ende - 1] + "x" + probe[ende - 1:])
    for start, ende, wert in ints[:3]:
        for delta in (1, 7):
            dazu(probe[:start] + str(wert + delta) + probe[ende:])
    gezaehlt = zaehl_probe(probe)
    if gezaehlt:
        dazu(gezaehlt)
    return varianten


def zaehl_probe(probe):
    """Zählt die Zeilen der letzten Lese-Anweisung. Die Nutzerlösung bleibt dieselbe."""
    teile = [a.strip() for a in probe.split(";") if a.strip()]
    if not teile:
        return None
    letzte = teile[-1]
    if re.search(r"\bselect\b", nackt(letzte), re.I) is None:
        return None
    teile[-1] = "SELECT COUNT(*) AS sqllab_zahl FROM (" + letzte + ")"
    return ";\n".join(teile)


def weitere_proben(aufgabe):
    """Weitere erfolgreiche Datenlagen, wenn die Beispieldaten das Prüfergebnis nicht ändern.

    Eine Lage bleibt nur, wenn die Musterlösung läuft, das Ergebnis neu ist und jede
    bereits akzeptierte Alternative dasselbe liefert.
    """
    tests = aufgabe.get("_tests") or []
    erfolgreiche = [t for t in tests if not t.get("error")]
    if len(erfolgreiche) >= 3 or not erfolgreiche:
        return
    basis = erfolgreiche[0]
    probe = basis.get("probe") or ""
    if not probe.strip():
        return
    vorhandene = []
    for t in erfolgreiche:
        ok_t, sp_t, ze_t, _, _, _ = lauf(t["setup"], aufgabe["solution"], t.get("probe") or "")
        if ok_t:
            vorhandene.append((sp_t, ze_t))
    if not vorhandene:
        return
    for neue in probe_varianten(probe):
        if len([t for t in tests if not t.get("error")]) >= 3:
            break
        geordnet = hat_order(neue)
        ok2, sp2, ze2, _, _, _ = lauf(basis["setup"], aufgabe["solution"], neue)
        if not ok2:
            continue
        if any(gleich(alt_sp, alt_ze, sp2, ze2, False) for alt_sp, alt_ze in vorhandene):
            continue
        if any(not alternativ_passt(basis["setup"], neue, sp2, ze2, code, geordnet) for code in aufgabe.get("alternatives") or []):
            continue
        tests.append(T(basis["setup"], neue))
        vorhandene.append((sp2, ze2))


def fertig(aufgabe, fehler):
    weitere_daten(aufgabe)
    weitere_proben(aufgabe)
    tests = []
    ergebnisse = []
    for t in aufgabe.pop("_tests"):
        probe = t.get("probe") or ""
        ok, sp, ze, geordnet, kurz, err = lauf(t["setup"], aufgabe["solution"], probe)
        if t.get("error"):
            # Die Lösung selbst muss laufen. Abgelehnt wird erst die Prüf-Abfrage danach.
            allein_ok, _, _, _, _, allein_err = lauf(t["setup"], aufgabe["solution"], "")
            if not allein_ok:
                fehler.append(f"{aufgabe['id']}: die Lösung selbst scheitert – {allein_err}")
            elif ok:
                fehler.append(f"{aufgabe['id']}: Fehler-Test ist nicht fehlgeschlagen")
            tests.append({
                "setup": t["setup"], "probe": probe, "expectError": True,
                "ordered": False, "columns": [], "rows": [], "expected": "abgelehnt", "input": [],
            })
            continue
        if not ok:
            fehler.append(f"{aufgabe['id']}: Musterlösung – {err}")
            continue
        ohne_namen = [s for s in sp if "(" in s]
        if ohne_namen:
            fehler.append(f"{aufgabe['id']}: Spalte {ohne_namen[0]!r} braucht einen Namen mit AS")
        text = tabelle_text(sp, ze, kurz if sp else kurz)
        tests.append({
            "setup": t["setup"], "probe": t.get("probe") or "", "ordered": geordnet,
            "columns": sp, "rows": ze, "expected": text, "input": [],
        })
        ergebnisse.append((sp, ze, geordnet, t))
    aufgabe["starter"] = STARTCODE
    aufgabe["tests"] = tests
    aufgabe["compare"] = "set"
    if ergebnisse:
        if len(ergebnisse) == 1 and len(ergebnisse[0][1]) <= 1 and not ergebnisse[0][3].get("probe"):
            fehler.append(f"{aufgabe['id']}: einzeiliges Ergebnis braucht einen zweiten Testdatensatz (extra=)")
        if len(ergebnisse) >= 2 and gleich(ergebnisse[0][0], ergebnisse[0][1], ergebnisse[1][0], ergebnisse[1][1], False):
            fehler.append(f"{aufgabe['id']}: der zweite Testdatensatz ändert das Ergebnis nicht")
    # Alternativen müssen jeden erfolgreichen Test bestehen und jeden Fehler-Test auslösen.
    # Falsche Lösungen scheitern am ersten Ergebnistest. Gibt es nur einen Fehler-Test,
    # darf die falsche Lösung gerade nicht abgelehnt werden.
    erfolgreiche = [t for t in aufgabe["tests"] if not t.get("expectError")]
    fehler_tests = [t for t in aufgabe["tests"] if t.get("expectError")]
    for code in aufgabe["alternatives"]:
        for t in erfolgreiche:
            ok, sp, ze, _, _, err = lauf(t["setup"], code, t["probe"])
            if not ok or not gleich(t["columns"], t["rows"], sp, ze, t["ordered"]):
                fehler.append(f"{aufgabe['id']}: Alternative fällt durch – {err or 'anderes Ergebnis'}\n{code}")
                break
        else:
            for t in fehler_tests:
                allein_ok, _, _, _, _, allein_err = lauf(t["setup"], code, "")
                ok, _, _, _, _, _ = lauf(t["setup"], code, t["probe"])
                if not allein_ok or ok:
                    fehler.append(f"{aufgabe['id']}: Alternative besteht den Fehler-Test nicht – {allein_err or 'wurde nicht abgelehnt'}\n{code}")
                    break
    if erfolgreiche:
        erster = erfolgreiche[0]
        for code in aufgabe["wrong"]:
            ok, sp, ze, _, _, err = lauf(erster["setup"], code, erster["probe"])
            if ok and gleich(erster["columns"], erster["rows"], sp, ze, erster["ordered"]):
                fehler.append(f"{aufgabe['id']}: falsche Lösung wird akzeptiert\n{code}")
    elif fehler_tests:
        t = fehler_tests[0]
        for code in aufgabe["wrong"]:
            ok, _, _, _, _, _ = lauf(t["setup"], code, t["probe"])
            if not ok:
                fehler.append(f"{aufgabe['id']}: falsche Lösung wird ebenfalls abgelehnt\n{code}")
    pruefe_text(aufgabe["task"], aufgabe["id"], fehler)
    pruefe_text(aufgabe["hint"], aufgabe["id"] + " Tipp", fehler)
    if ergebnisse:
        sp, ze, _, _ = ergebnisse[0]
        aufgabe["task"] = aufgabe["task"].rstrip() + "\n\n" + block(tabelle_text(sp, ze, ""))
        if len([e for e in ergebnisse]) > 1:
            aufgabe["task"] += "\n\nBeim Prüfen wird dieselbe Frage noch mit anderen Zeilen gestellt."


def main():
    fehler = []
    if sorted(l["id"] for l in LESSONS) != [f"l{i:02d}" for i in range(1, len(LESSONS) + 1)]:
        fehler.append("Lektions-Ids sind nicht lückenlos l01, l02, …")
    textfehler, ohne = erklaerungen.anwenden(LESSONS, lauf)
    fehler += textfehler
    if ohne:
        fehler.append("ohne ausführlichen Text: " + ", ".join(ohne))
    for l in LESSONS:
        if len(l["exercises"]) != 8:
            fehler.append(f"{l['id']}: {len(l['exercises'])} Aufgaben statt 8")
        if len(l["quiz"]) < 3:
            fehler.append(f"{l['id']}: zu wenig Quiz")
        ok, _, _, _, _, err = lauf(l["database"], l["example"])
        if not ok:
            fehler.append(f"{l['id']}: Beispiel – {err}")
        alts = 0
        for a in l["exercises"]:
            fertig(a, fehler)
            alts += len(a["alternatives"])
            if not a["wrong"]:
                fehler.append(f"{a['id']}: keine falsche Lösung")
        if alts < 2:
            fehler.append(f"{l['id']}: zu wenige Alternativen")
    katalog = {"levels": []}
    for stufe in freie.LEVELS:
        uebungen = []
        praefix = {"leicht": "fl", "mittel": "fm", "schwer": "fs"}[stufe["id"]]
        for i, a in enumerate(stufe["exercises"], 1):
            a["id"] = f"{praefix}{i}"
            if not a.get("topic"):
                fehler.append(f"{a['id']}: Thema fehlt")
            fertig(a, fehler)
            uebungen.append(a)
        katalog["levels"].append({
            "id": stufe["id"], "title": stufe["title"], "description": stufe["description"], "exercises": uebungen,
        })
    if fehler:
        print("\n".join(fehler))
        print(f"\n{len(fehler)} Fehler")
        return 1
    kurs = {"stages": STAGES, "lessons": LESSONS, "glossary": GLOSSARY}
    os.makedirs(AUSGABE, exist_ok=True)
    with open(os.path.join(AUSGABE, "Lektionen.json"), "w", encoding="utf-8", newline="\n") as f:
        json.dump(kurs, f, ensure_ascii=False, indent=2)
        f.write("\n")
    with open(os.path.join(AUSGABE, "FreieAufgaben.json"), "w", encoding="utf-8", newline="\n") as f:
        json.dump(katalog, f, ensure_ascii=False, indent=2)
        f.write("\n")
    n_auf = sum(len(l["exercises"]) for l in LESSONS)
    n_quiz = sum(len(l["quiz"]) for l in LESSONS)
    n_frei = sum(len(s["exercises"]) for s in katalog["levels"])
    alle = [a for l in LESSONS for a in l["exercises"]] + [a for s in katalog["levels"] for a in s["exercises"]]
    verteilung = {}
    for a in alle:
        n = len([t for t in a["tests"] if not t.get("expectError")])
        verteilung[n] = verteilung.get(n, 0) + 1
    print(f"{len(LESSONS)} Lektionen, {n_auf} Aufgaben, {n_quiz} Quizfragen, {len(GLOSSARY)} Begriffe, {n_frei} freie Aufgaben")
    print("Erfolgreiche Testdatensätze:", ", ".join(f"{n}→{verteilung[n]}" for n in sorted(verteilung)))
    return 0


if __name__ == "__main__":
    sys.exit(main())
