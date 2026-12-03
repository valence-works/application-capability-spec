"""Fixture entry point. Write one event per configured SQLite sink."""
import json
import os
import sqlite3

sinks = json.loads(os.environ["FIXTURE_SINKS"])
for name, path in sinks.items():
    with sqlite3.connect(path) as db:
        db.execute("CREATE TABLE IF NOT EXISTS events(sink TEXT)")
        db.execute("INSERT INTO events VALUES (?)", (name,))
