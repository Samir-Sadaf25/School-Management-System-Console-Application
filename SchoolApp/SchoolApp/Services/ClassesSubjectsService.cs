using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;
using SchoolApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SchoolApp.Services
{
    public class ClassesSubjectsService : IClassesSubjectsService
    {
        public readonly AppDbContext _db;
        public ClassesSubjectsService(AppDbContext db) => _db = db;

        public bool assignteacher(int teacherId, int classRoomId, int subjectId)
        {
            var exists = _db.TeacherAssignments.Any(a => a.TeacherId == teacherId && a.ClassRoomId == classRoomId && a.SubjectId == subjectId);
            if (exists)
                return false;
            var assignment = new TeacherAssignment
            {
                TeacherId = teacherId,
                ClassRoomId = classRoomId,
                SubjectId = subjectId
            };
            _db.TeacherAssignments.Add(assignment);
            _db.SaveChanges();
            return true;
        }

        public IEnumerable<TeacherAssignment> getAll()
        {
            return _db.TeacherAssignments.OrderBy(a => a.ClassRoom.Name).ThenBy(a => a.Subject.Name).ToList(); // shows assignments grouped by class, then subject
        }

        public IEnumerable<TeacherAssignment> GetByClass(int classRoomId)
        {
            return _db.TeacherAssignments.Where(a => a.ClassRoomId == classRoomId).ToList();
        }

        public IEnumerable<TeacherAssignment> getByTeacher(int teacherId)
        {
            return _db.TeacherAssignments.Where(a => a.TeacherId == teacherId).ToList();
        }

        public bool removeAssignment(int assignmentId)
        {
            var assignment = _db.TeacherAssignments.SingleOrDefault(a => a.Id == assignmentId);
            if (assignment == null)
                return false;
            _db.TeacherAssignments.Remove(assignment);
            _db.SaveChanges();
            return true;
        }

        public bool AssignSubjectToClass(int classId, int subjectId)
        {

            var clsExists = _db.ClassRooms.Any(c => c.Id == classId);
            var subjExists = _db.Subjects.Any(s => s.Id == subjectId);
            if (!clsExists || !subjExists) return false;

            var exists = _db.ClassSubjects.Any(cs => cs.ClassRoomId == classId && cs.SubjectId == subjectId);
            if (exists)
                return false;

            var csEntity = new ClassSubject
            {
                ClassRoomId = classId,
                SubjectId = subjectId
            };
            _db.ClassSubjects.Add(csEntity);
            _db.SaveChanges();
            return true;
        }

        public bool IsAssignedTeacher(string className, string subjectName, User teacher)
        {
            var cls = _db.ClassRooms.SingleOrDefault(c => c.Name == className);
            if (cls == null)
                return false;

            return _db.TeacherAssignments.Any(a => a.ClassRoomId == cls.Id && a.TeacherId == teacher.Id);
        }

        public bool IsAssignedTeachertoClass(string className, User teacher)
        {
            var cls = _db.ClassRooms.FirstOrDefault(c => c.Name == className);
            if (cls == null)
                return false;

            return _db.TeacherAssignments.Any(a => a.ClassRoomId == cls.Id && a.TeacherId == teacher.Id);
        }

        public IDictionary<string, List<string>> GetAssignedClassesSubjects(User teacher)
        {
            var assignments = _db.TeacherAssignments.Where(a => a.TeacherId == teacher.Id)
            .Include(a => a.ClassRoom)
            .Include(a => a.Subject).ToList();

            return assignments.GroupBy(a => a.ClassRoom.Name)
                .ToDictionary(g => g.Key,
                    g => g.Select(a => a.Subject.Name)
                    .Distinct().ToList()
                );
        }
    }
}
