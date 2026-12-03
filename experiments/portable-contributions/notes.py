"""End-user CLI for a non-Elsa, non-CShells fixture."""
import argparse
import os
import sqlite3

parser = argparse.ArgumentParser()
parser.add_argument("action", choices=("add", "list"))
parser.add_argument("text", nargs="?")
args = parser.parse_args()
with sqlite3.connect(os.environ["NOTES_DATABASE"]) as db:
    if args.action == "add":
        db.execute("CREATE TABLE IF NOT EXISTS notes(message TEXT NOT NULL)")
        db.execute("INSERT INTO notes VALUES (?)", (args.text,))
    else:
        for (message,) in db.execute("SELECT message FROM notes ORDER BY rowid"):
            print(message)
