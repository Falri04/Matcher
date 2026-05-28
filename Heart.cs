using System;
using System.Collections.Generic;
using System.Text;

namespace Matcher
{
    public class Heart
    {
        public string Id { get; set; }
        public string BloodType { get; set; }
        public double DonorWeightKg { get; set; }
        public int IschemicTimeMinutes { get; set; } // Zeit seit Entnahme

        public Heart(string id, string bloodType, double donorWeightKg, int ischemicTimeMinutes)
        {
            Id = id;
            BloodType = bloodType;
            DonorWeightKg = donorWeightKg;
            IschemicTimeMinutes = ischemicTimeMinutes;
        }
    }
}
