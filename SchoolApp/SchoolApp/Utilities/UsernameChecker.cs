using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SchoolApp.Utilities
{
    public class UsernameChecker : IUsernameChecker
    {
        public bool IsValid(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) 
                return false;
           
            return Regex.IsMatch(username, @"^[a-zA-Z0-9._\-]+$");
        }
    }
}
