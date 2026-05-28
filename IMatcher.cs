using System;
using System.Collections.Generic;
using System.Text;

namespace Matcher
{
    internal interface IMatcher
    {
        bool Match(Patient patient, Heart heart);
    }
}
