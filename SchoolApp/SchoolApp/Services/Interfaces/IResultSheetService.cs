using SchoolApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Services.Interfaces
{
    public interface IResultSheetService
    {
        List<ResultRowDto> GetResultsOfAllStudents(ClassRoom classEntity, Subject subjectEntity);
        List<ResultRowDto> GetAllResultsOfStudent(ClassRoom classEntity, string studentName, User teacher);
        bool InsertGrade(ClassRoom classEntity, Subject subjectEntity, string studentName, string termName, double grade, User teacher);
        bool AddRecordsToSheets(ClassRoom classEntity, string studentName, User teacher);
        bool RemoveRecordsFromSheets(ClassRoom classEntity, string studentName, User teacher);
    }
}
