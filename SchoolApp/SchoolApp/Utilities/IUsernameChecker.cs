using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Utilities
{
    public interface IUsernameChecker
    {
        bool isValid(string username);
    }
}
