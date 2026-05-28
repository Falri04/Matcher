using System;
using System.Collections.Generic;

namespace Matcher;


    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== EuroTrans HeartMatcher System Initialisiert ===\n");

            
            List<Patient> patients = new List<Patient>
            {
                new Patient("P-001", "Max Mustermann", "A+", 95, 80.0),
                new Patient("P-002", "Anna Schmidt", "O-", 80, 60.0),
                new Patient("P-003", "John Doe", "B+", 40, 90.0)
            };

            List<Heart> availableHearts = new List<Heart>
            {
                new Heart("H-100", "A+", 78.0, 45),  
                new Heart("H-200", "O-", 85.0, 30),  
                new Heart("H-300", "B+", 92.0, 60)   
            };

            IMatcher matcher = new SimpleMatcher();
            List<Candidate> activeCandidates = new List<Candidate>();

            
            foreach (var heart in availableHearts)
            {
                Console.WriteLine($"Prüfe Spenderherz {heart.Id} (Blutgruppe {heart.BloodType})...");

                foreach (var patient in patients)
                {
                    if (matcher.Match(patient, heart))
                    {
                        
                        Candidate dynamicCandidate = new Candidate(patient, heart);
                        activeCandidates.Add(dynamicCandidate);

                        dynamicCandidate.DisplayCandidateInfo();
                    }
                }
                Console.WriteLine(new string('-', 50));
            }

            
            Console.WriteLine($"\nMatching beendet. Anzahl generierter Kandidaten-Paare: {activeCandidates.Count}");
        }
    }
