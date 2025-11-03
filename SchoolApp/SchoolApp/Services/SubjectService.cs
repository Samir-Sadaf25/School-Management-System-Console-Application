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
    public class SubjectService : ISubjectService
    {
        private readonly AppDbContext _db;
        public SubjectService(AppDbContext db) => _db = db;
        
        public Subject Create(string name)
        {
            var subject = new Subject { Name = name};
            _db.Subjects.Add(subject);
            _db.SaveChanges();
            return subject;

        }

        public bool Delete(int id)
        {
            var subject = getById(id);
            if(subject == null) 
                return false;
            var hasAssignments = _db.TeacherAssignments.Any(a => a.SubjectId == id);
            var hasGrades = _db.Grades.Any(g => g.SubjectId == id);
            if (hasAssignments || hasGrades)
                return false;
            _db.Subjects.Remove(subject);
            _db.SaveChanges();
            return true;
        }

        public IEnumerable<Subject> getAll()
        {
            return _db.Subjects.OrderBy(s => s.Name).ToList();

        }

        public Subject getById(int id)
        {
            return _db.Subjects.SingleOrDefault(s => s.Id == id);
        }

        public Subject getByName(string name)
        {
            return _db.Subjects.SingleOrDefault(s => s.Name == name);
        }

        public bool Update(int id, string name)
        {
            var subject = getById(id);
            if(subject == null )
                return false;
            subject.Name = name;
            _db.SaveChanges();
            return true;
        }
        
        
    }
}
