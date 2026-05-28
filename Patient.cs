using System;
using System.Collections.Generic;
using System.Text;

namespace Matcher
{
    public class Patient
    {
  
            public string Id { get; set; }
            public string Name { get; set; }
            public string BloodType { get; set; }
            public int UrgencyScore { get; set; } // Höher = Dringender
            public double WeightKg { get; set; }

            public Patient(string id, string name, string bloodType, int urgencyScore, double weightKg)
            {
                Id = id;
                Name = name;
                BloodType = bloodType;
                UrgencyScore = urgencyScore;
                WeightKg = weightKg;
            }
        }
    }
