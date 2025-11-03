using SchoolApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Services.Interfaces
{
    public interface ISubjectService
    {
        IEnumerable<Subject> getAll();
        Subject getById(int id);
        Subject getByName(string name);
        Subject Create(string name);
        bool Update(int id,string name);
        bool Delete(int id);

    }
}
