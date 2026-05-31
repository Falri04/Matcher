# Matcher
# EuroTrans HeartMatcher I

Ein modernes Patientenverwaltungs- und Suchsystem für die europaweite, automatisierte Vermittlung von Spenderherzen an registrierte Empfänger.

## Hauptfunktionen & Architektur

Das System gleicht in Echtzeit gemeldete Spenderherzen mit wartenden Patienten ab, um kritische Transport- und Wartezeiten zu minimieren. 

* **Datenmodell (Core Entities):**
  * `Patient`: Enthält Vitaldaten, Dringlichkeits-Score (`UrgencyScore`) und den aktuellen Standort.
  * `Heart`: Enthält medizinische Daten des Organs, die verstrichene Ischämiezeit (`IschemicTimeMinutes`) sowie den Entnahmeort.
  * `Candidate`: Repräsentiert eine erfolgreiche Paarung aus Patient und kompatiblem Herz.
  * `MatchReport`: Generiert ein detailliertes Protokoll für das medizinische Personal bei erfolgreicher Zuteilung.

* **Matching-Algorithmen (`IMatcher`):**
  * **`SimpleMatcher`:** Validiert medizinische Basiskriterien wie die exakte Blutgruppenübereinstimmung sowie die physische Herzgröße über das Körpergewicht (Toleranzbereich ± 20%).
  * **`ComplexMatcher`:** Erweitert die Basisprüfung um zeitkritische Faktoren (Max. Ischämiezeit von 4 Stunden) und gewichtet die Organvergabe dynamisch anhand der Dringlichkeit des Patienten.

## Projektstruktur

Das Projekt ist modular und einfach strukturiert:
```text
├── Program.cs       # Hauptprogramm (Laufzeittest & Simulation)
├── IMatcher.cs      # Interface & Implementierungen (SimpleMatcher, ComplexMatcher)
├── Patient.cs       # Domänenmodell für den Empfänger
├── Heart.cs         # Domänenmodell für das Spenderorgan
├── Candidate.cs     # Verknüpfungsobjekt bei erfolgreichem Match
└── MatchReport.cs   # Protokollierungs- und Berichtswesen
