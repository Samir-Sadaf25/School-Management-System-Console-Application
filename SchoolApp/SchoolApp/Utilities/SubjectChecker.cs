using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Utilities
{
    public class SubjectChecker : IsubjectChecker
    {
        public bool isValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;
            var trimmed = name.Trim();
            return trimmed.Length >= 2 && trimmed.Length <= 100;
        }
    }
}
