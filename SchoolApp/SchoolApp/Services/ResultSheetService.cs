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
    public class ResultSheetService : IResultSheetService
    {

        private readonly AppDbContext _db;

        public ResultSheetService(AppDbContext db) => _db = db;

        public bool AddRecordsToSheets(ClassRoom classEntity, string studentName, User teacher)
        {
            var subjects = _db.TeacherAssignments
                .Where(a => a.TeacherId == teacher.Id && a.ClassRoomId == classEntity.Id)
                .Select(a => a.SubjectId)
                .Distinct()
                .ToList();

            bool added = false;
            foreach (var subjectId in subjects)
            {
                var exists = _db.ResultSheets.Any(r =>
                    r.ClassRoomId == classEntity.Id &&
                    r.SubjectId == subjectId &&
                    r.StudentName == studentName);

                if (!exists)
                {
                    _db.ResultSheets.Add(new ResultSheet
                    {
                        ClassRoomId = classEntity.Id,
                        SubjectId = subjectId,
                        StudentName = studentName
                    });
                    added = true;
                }
            }

            if (added)
            {
                _db.SaveChanges();
                return true;
            }

            return false;
        }
        public List<ResultRowDto> GetAllResultsOfStudent(ClassRoom classEntity, string studentName, User teacher)
        {
            return _db.ResultSheets.Where(r => r.ClassRoomId == classEntity.Id && r.StudentName == studentName).Select(r => new ResultRowDto
            {
                SubjectId = r.SubjectId,
                FirstTerm = r.FirstTerm,
                MidTerm = r.MidTerm,
                FinalTerm = r.FinalTerm
            }).ToList();
        }

        public List<ResultRowDto> GetResultsOfAllStudents(ClassRoom classEntity, Subject subjectEntity)
        {
            return _db.ResultSheets.Where(r => r.ClassRoomId == classEntity.Id && r.SubjectId == subjectEntity.Id).Select(r => new ResultRowDto
            {
                StudentName = r.StudentName,
                FirstTerm = r.FirstTerm,
                MidTerm = r.MidTerm,
                FinalTerm = r.FinalTerm,

            }
            ).ToList();
        }

        public bool InsertGrade(ClassRoom classEntity, Subject subjectEntity, string studentName, string termName, double grade, User teacher)
        {
            var record = _db.ResultSheets.FirstOrDefault(r =>
            r.ClassRoomId == classEntity.Id &&
            r.SubjectId == subjectEntity.Id &&
            r.StudentName == studentName);

            if (record == null)
                return false;

            switch (termName.ToLowerInvariant())
            {
                case "1st":
                    record.FirstTerm = grade;
                    break;
                case "mid":
                    record.MidTerm = grade;
                    break;
                case "final":
                    record.FinalTerm = grade;
                    break;
                default:
                    return false;
            }

            _db.SaveChanges();
            return true;
        }

        public bool RemoveRecordsFromSheets(ClassRoom classEntity, string studentName, User teacher)
        {
            var subjects = _db.TeacherAssignments
            .Where(a => a.TeacherId == teacher.Id && a.ClassRoomId == classEntity.Id)
            .Select(a => a.SubjectId).Distinct().ToList();

            var records = _db.ResultSheets.Where(r => r.ClassRoomId == classEntity.Id &&
                            r.StudentName == studentName &&
                            subjects.Contains(r.SubjectId)).ToList();

            if (!records.Any())
                return false;

            _db.ResultSheets.RemoveRange(records);
            _db.SaveChanges();
            return true;
        }
    }
}
