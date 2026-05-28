using System;
using System.Collections.Generic;
using System.Text;

namespace Matcher
{
    public class Candidate
    {
        public Patient Patient { get; private set; }
        public Heart Heart { get; private set; }
        public DateTime MatchTimestamp { get; private set; }

        public Candidate(Patient patient, Heart heart)
        {
            Patient = patient ?? throw new ArgumentNullException(nameof(patient));
            Heart = heart ?? throw new ArgumentNullException(nameof(heart));
            MatchTimestamp = DateTime.UtcNow;
        }

        public void DisplayCandidateInfo()
        {
            Console.WriteLine($"[MATCH GEFUNDEN] Patient: {Patient.Name} (ID: {Patient.Id}) erhält Herz (ID: {Heart.Id})");
        }
    }
}
