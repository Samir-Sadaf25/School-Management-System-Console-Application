using SchoolApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Services.Interfaces
{
    public interface IClassesSubjectsService
    {
        IEnumerable<TeacherAssignment> getAll();
        bool assignteacher(int teacherId, int classRoomId, int subjectId);
        bool removeAssignment(int assignmentId);
        IEnumerable<TeacherAssignment> getByTeacher(int teacherId);
        IEnumerable<TeacherAssignment> GetByClass(int classRoomId);
        public bool AssignSubjectToClass(int classId, int subjectId);

        bool IsAssignedTeacher(string className, string subjectName, User teacher);
        bool IsAssignedTeachertoClass(string className, User teacher);
        IDictionary<string, List<string>> GetAssignedClassesSubjects(User teacher);
    }
}
