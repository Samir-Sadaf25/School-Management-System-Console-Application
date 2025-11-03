using SchoolApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Services.Interfaces
{
    public interface ITeacherService
    {
        IEnumerable<User> GetAll();
        User GetById(int id);
        User GetByUserName(string userName);
        User Create(string fullname,string username,string password);
        bool Update(int id, string fullName, string newPassword = null);
        bool Delete(int id);

    }
}
