using System;
using System.Collections.Generic;
using System.Text;

namespace Matcher
{
   
        public class SimpleMatcher : IMatcher
        {
            /// <summary>
            /// Überprüft grundlegende medizinische Kriterien: Blutgruppe und Gewichtskompatibilität.
            /// </summary>
            public bool Match(Patient patient, Heart heart)
            {
                if (patient == null || heart == null) return false;

                // 1. Kriterium: Blutgruppenkompatibilität (Vereinfacht: Müssen exakt übereinstimmen)
                if (patient.BloodType != heart.BloodType) return false;

                // 2. Kriterium: Gewichtskompatibilität (Herzgröße muss zum Empfänger passen, z.B. +/- 20%)
                double weightRatio = heart.DonorWeightKg / patient.WeightKg;
                if (weightRatio < 0.8 || weightRatio > 1.2) return false;
                return true;
            }
        }
    }
