using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SchoolApp.Utilities
{
    internal class ClassChecker : IClassChecker
    {
        public bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            var trimmed = name.Trim();
            return trimmed.Length >= 2 && trimmed.Length <= 100;
        }
    }
}
