using SchoolApp.Data;
using SchoolApp.Models;
using SchoolApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Services
{
    public class ClassService : IClassService
    {
        private readonly AppDbContext _db;
        public ClassService(AppDbContext db) => _db = db;

        public ClassRoom Create(string name)
        {
            var cls = new ClassRoom { Name = name };
            _db.ClassRooms.Add(cls);
            _db.SaveChanges();
            return cls;
        }

        public bool Delete(int id)
        {
            var cls = GetById(id);
            if(cls == null) return false;
            var hasStudents = _db.Students.Any(s => s.ClassRoomId == id);
            var hasAssignments = _db.TeacherAssignments.Any(a => a.ClassRoomId == id);
            if (hasStudents || hasAssignments) return false;
            _db.ClassRooms.Remove(cls);
            _db.SaveChanges();
            return true;
        }

        public IEnumerable<ClassRoom> GetAll() 
        {
            return _db.ClassRooms.OrderBy(c => c.Name).ToList();
        }

        public ClassRoom GetById(int id)
        {
            return _db.ClassRooms.SingleOrDefault(c => c.Id == id);
        }

        public ClassRoom GetByName(string name)
        {
            return _db.ClassRooms.SingleOrDefault(c => c.Name == name);
        }

        public bool Update(int id, string name)
        {
            var cls = GetById(id);
            if (cls == null) return false;
            cls.Name = name;
            _db.SaveChanges();
            return true;
        }
    }
}
