using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SchoolApp.Utilities
{
    public class UsernameChecker
    {
        public bool IsValid(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return false;
            var trimmed = username.Trim();
            return Regex.IsMatch(trimmed, @"^[a-zA-Z0-9_]{3,20}$");
        }
    }
}
