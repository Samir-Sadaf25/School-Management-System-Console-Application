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
    public class TeacherService : ITeacherService
    {
        private readonly AppDbContext _db;
        public TeacherService(AppDbContext db) => _db = db;

        public User Create(string fullname, string username, string password)
        {
            var teacher = new User
            { 
                FullName = fullname,
                Username = username,
                Password = password,
                UserType = UserType.Teacher,
            
            };
            _db.Users.Add(teacher);
            _db.SaveChanges();
            return teacher;
        }

        public bool Delete(int id)
        {
            var teacher = GetById(id);
            if (teacher == null)
                return false;
            var hasAssignments = _db.TeacherAssignments.Any(a => a.TeacherId == id);
            var hasGrades = _db.Grades.Any(g => g.TeacherId == id);
            if (hasAssignments || hasGrades)
                return false;
            _db.Users.Remove(teacher);
            _db.SaveChanges();
            return true;
        }

        public IEnumerable<User> GetAll()
        {
            return _db.Users.Where(u => u.UserType == UserType.Teacher).OrderBy(u => u.FullName).ToList();
        }

        public User GetById(int id)
        {
            return _db.Users.SingleOrDefault(u => u.Id == id && u.UserType == UserType.Teacher);
        }

        public User GetByUserName(string userName)
        {
            return _db.Users.SingleOrDefault(u => u.Username == userName);
        }

        public bool Update(int id, string fullName, string newPassword = null)
        {
            var teacher = GetById(id);
            if(teacher == null)
                return false;
            teacher.FullName = fullName;
            if (!string.IsNullOrEmpty(newPassword))
                  teacher.Password = newPassword;
            _db.SaveChanges();
            return true;
            
            
        }
    }
}
