using SchoolApp.Models;
using SchoolApp.Services;
using SchoolApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Panels
{
    public class TeacherPanel
    {
        private readonly IClassesSubjectsService _classesSubjectsService;
        private readonly IClassService _classService;
        private readonly ISubjectService _subjectService;
        private readonly IResultSheetService _resultSheetService;
        private readonly User _currentUser;


        public TeacherPanel(IClassesSubjectsService classesSubjectsService,
    IClassService classService,
    ISubjectService subjectService,
    IResultSheetService resultSheetService,
    User currentUser)
        {
            _classesSubjectsService = classesSubjectsService;
            _classService = classService;
            _subjectService = subjectService;
            _currentUser = currentUser;
            _resultSheetService = resultSheetService;
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Welcome {_currentUser.FullName}, please select an option:");
                Console.WriteLine();
                Console.WriteLine("1) View grades");
                Console.WriteLine("2) Insert grades");
                Console.WriteLine("3) Add students");
                Console.WriteLine("4) Remove students");
                Console.WriteLine("5) Logout");
                Console.Write("Select: ");
                var choice = (Console.ReadLine() ?? string.Empty).Trim();

                switch (choice)
                {
                    case "1":
                        ViewGradesMenu();
                        break;
                    case "2":
                        InsertGrades();
                        break;
                    case "3":
                        AddStudent();
                        break;
                    case "4":
                        RemoveStudent();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Invalid option. Press Enter.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private void ViewGradesMenu()
        {
            Console.Clear();
            Console.WriteLine("1) View class grades");
            Console.WriteLine("2) View student grades");
            Console.Write("Select: ");
            var opt = Console.ReadLine().Trim();
            if (opt == "1")
                viewClassGrades();
            else if (opt == "2")
                viewStudentGrades();
            else
            {
                Console.WriteLine("Invalid..press enter.");
                Console.ReadLine();
            }
        }

        private void viewClassGrades()
        {

            Console.WriteLine("Please provide following information to view grades:");
            Console.Write("Class name: ");
            var className = Console.ReadLine().Trim();
            Console.Write("Subject name: ");
            var subjectName = Console.ReadLine().Trim();

            if (!_classesSubjectsService.IsAssignedTeacher(className, subjectName, _currentUser))
            {
                Console.WriteLine("You are not assigned to this class/subject..press enter.");
                Console.ReadLine();
                return;
            }

            var classEntity = _classService.GetByName(className);
            var subjectEntity = _subjectService != null ? _subjectService.getByName(subjectName) : _subjectService.getByName(subjectName);

            var results = _resultSheetService.GetResultsOfAllStudents(classEntity, subjectEntity);
            if (results == null || !results.Any())
            {
                Console.WriteLine("No students or results found..press enter");
                Console.ReadLine();
                return;
            }

            Console.WriteLine();
            Console.WriteLine(string.Format("{0,-25} {1,-8} {2,-8} {3,-8}", "Name", "1st", "Mid", "Final"));
            foreach (var r in results)
            {
                Console.WriteLine(string.Format("{0,-25} {1,-8} {2,-8} {3,-8}", r.StudentName, r.FirstTerm, r.MidTerm, r.FinalTerm));
            }

            Console.ReadLine();
        }
        private void InsertGrades()
        {
            Console.WriteLine("please provide following information to insert grades:");
            Console.Write("Class name: ");
            var className = Console.ReadLine().Trim();
            Console.Write("Subject name: ");
            var subjectName = Console.ReadLine().Trim();

            if (!_classesSubjectsService.IsAssignedTeacher(className, subjectName, _currentUser))
            {
                Console.WriteLine("you are not assigned to this class/subject..press enter");
                Console.ReadLine();
                return;
            }

            var classEntity = _classService.GetByName(className);
            var subjectEntity = _subjectService.getByName(subjectName);

            Console.Write("Student name: ");
            var studentName = Console.ReadLine().Trim();

            // ensure student exists in result sheet
            var enrolled = _resultSheetService.GetAllResultsOfStudent(classEntity, studentName, _currentUser);
            if (enrolled == null || !enrolled.Any())
            {
                Console.WriteLine("student is not enrolled in this class..press enter.");
                Console.ReadLine();
                return;
            }

            Console.Write("Term name (1st, mid, final): ");
            var term = Console.ReadLine().Trim();
            if (!(term == "1st" || term == "mid" || term == "final"))
            {
                Console.WriteLine("Invalid term. Press Enter.");
                Console.ReadLine();
                return;
            }

            Console.Write("Grade (0.00 - 5.00): ");
            if (!double.TryParse(Console.ReadLine(), out double grade) || grade < 0.0 || grade > 5.0)
            {
                Console.WriteLine("Invalid grade..press enter.");
                Console.ReadLine();
                return;
            }

            var ok = _resultSheetService.InsertGrade(classEntity, subjectEntity, studentName, term, grade, _currentUser);
            Console.WriteLine(ok ? "Grade inserted successfully...press enter." : "failed to insert grade..press enter.");
            Console.ReadLine();
        }
        private void viewStudentGrades()
        {
            Console.WriteLine("Please provide following information to view grades:");
            Console.Write("Class name: ");
            var className = Console.ReadLine().Trim();

            if (!_classesSubjectsService.IsAssignedTeachertoClass(className, _currentUser))
            {
                Console.WriteLine("You are not assigned to this class... press enter");
                Console.ReadLine();
                return;
            }

            Console.Write("Student name: ");
            var studentName = Console.ReadLine().Trim();

            var classEntity = _classService.GetByName(className);
            var subjectWiseResults = _resultSheetService.GetAllResultsOfStudent(classEntity, studentName, _currentUser);
            if (subjectWiseResults == null || !subjectWiseResults.Any())
            {
                Console.WriteLine("No results found for this student...press enter.");
                Console.ReadLine();
                return;
            }
            Console.WriteLine();
            Console.WriteLine(string.Format("{0,-25} {1,-8} {2,-8} {3,-8}", "Subject", "1st", "Mid", "Final"));
            foreach (var s in subjectWiseResults)
            {
                var subject = _subjectService.getById(s.SubjectId);
                Console.WriteLine(string.Format("{0,-25} {1,-8} {2,-8} {3,-8}", subject.Name, s.FirstTerm, s.MidTerm, s.FinalTerm));
            }
            Console.ReadLine();

        }
        private void AddStudent()
        {
            Console.WriteLine("Please provide following information to add a student:");
            Console.Write("Class name: ");
            var className = Console.ReadLine().Trim();

            if (!_classesSubjectsService.IsAssignedTeachertoClass(className, _currentUser))
            {
                Console.WriteLine("You are not assigned to this class...press enter.");
                Console.ReadLine();
                return;
            }

            var classEntity = _classService.GetByName(className);

            Console.Write("Student name: ");
            var studentName = Console.ReadLine().Trim();

            var ok = _resultSheetService.AddRecordsToSheets(classEntity, studentName, _currentUser);
            Console.WriteLine(ok ? "Student added successfully.." : "Student already exists or failed.. press enter");
            Console.ReadLine();
        }
        private void RemoveStudent()
        {
            Console.WriteLine("Please provide following information to remove a student:");
            Console.Write("Class name: ");
            var className = Console.ReadLine().Trim();

            if (!_classesSubjectsService.IsAssignedTeachertoClass(className, _currentUser))
            {
                Console.WriteLine("You are not assigned to this class...press enter.");
                Console.ReadLine();
                return;
            }

            var classEntity = _classService.GetByName(className);
            Console.Write("Student name: ");
            var studentName = (Console.ReadLine() ?? string.Empty).Trim();

            var ok = _resultSheetService.RemoveRecordsFromSheets(classEntity, studentName, _currentUser);
            Console.WriteLine(ok ? "Student removed successfully.." : "Failed to remove student..press enter.");
            Console.ReadLine();
        }
    }
}
