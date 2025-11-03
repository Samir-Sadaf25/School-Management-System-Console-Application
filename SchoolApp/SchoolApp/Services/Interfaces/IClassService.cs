using SchoolApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Services.Interfaces
{
    public interface IClassService
    {
        IEnumerable<ClassRoom> GetAll(); //return all class records in the system
        ClassRoom GetById(int id);
        ClassRoom GetByName(string name);
        ClassRoom Create(string name);
        bool Update(int id, string name);
        bool Delete(int id);
    }
}
