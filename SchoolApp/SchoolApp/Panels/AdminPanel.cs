using Microsoft.EntityFrameworkCore.Query.Internal;
using SchoolApp.Data;
using SchoolApp.Models;
using SchoolApp.Services;
using SchoolApp.Services.Interfaces;
using SchoolApp.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Panels
{
    public class AdminPanel
    {
        private readonly IClassService _classService;
        private readonly ISubjectService _subjectService;
        private readonly ITeacherService _teacherService;
        private readonly IClassesSubjectsService _classesSubjectsService;
        private readonly IClassChecker _classChecker;
        private readonly IsubjectChecker _subjectChecker;
        private readonly IUsernameChecker _usernameChecker;

        public AdminPanel(
            IClassService classService,
            ISubjectService subjectService,
            ITeacherService teacherService,
            IClassesSubjectsService classesSubjectsService,
            IClassChecker classChecker,
            IsubjectChecker subjectChecker,
            IUsernameChecker usernameChecker)
        {
            _classService = classService;
            _subjectService = subjectService;
            _teacherService = teacherService;
            _classesSubjectsService = classesSubjectsService;
            _classChecker = classChecker;
            _subjectChecker = subjectChecker;
            _usernameChecker = usernameChecker;
        }

        public void Run(User admin)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"--------- Welcome {admin.FullName} -----------");
                Console.WriteLine();
                Console.WriteLine("1. Create Class");
                Console.WriteLine("2. Create Subject");
                Console.WriteLine("3. Create Teacher");
                Console.WriteLine("4. View classes");
                Console.WriteLine("5. View subjects");
                Console.WriteLine("6. View teachers");
                Console.WriteLine("7. Logout");
                Console.Write("Please Select an option: ");
                var choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        CreateClass();
                        break;
                    case "2":
                        CreateSubject();
                        break;
                    case "3":
                        createTeacher();
                        break;
                    case "4":
                        ViewClasses();
                        break;
                    case "5":
                        ViewSubjects();
                        break;
                    case "6":
                        ViewTeachers();
                        break;
                    case "7":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Press Enter.");
                        Console.ReadLine();
                        break;
                }
            }


        }
        private void CreateClass()
        {
            Console.WriteLine();
            Console.Write("Class Name: ");
            var name = Console.ReadLine()?.Trim();
            if (!_classChecker.IsValidName(name))
            {
                Console.WriteLine("Invalid name. Press Enter.");
                Console.ReadLine();
                return;
            }
            if (_classService.GetByName(name) != null)
            {
                Console.WriteLine("Class already exists. Press Enter.");
                Console.ReadLine();
                return;
            }
            _classService.Create(name);
            Console.WriteLine("Class created successfully. press enter");
            Console.ReadLine();
        }
        private void CreateSubject()
        {
            Console.WriteLine();
            Console.WriteLine("Please provide information to create new subject");
            Console.Write("Subject name: ");
            var name = Console.ReadLine()?.Trim();
            if (!_subjectChecker.isValidName(name))
                Console.WriteLine("Invalid subject name. press enter");
            if (_subjectService.getByName(name) != null)
                Console.WriteLine("subject alrady exists");
            _subjectService.Create(name);
            Console.WriteLine("subject created successfully..please enter");
            Console.ReadLine();
        }
        private void createTeacher()
        {
            Console.WriteLine();
            Console.WriteLine("Please provide information to create new teacher");
            Console.Write("Teacher full name: ");
            var fullname = Console.ReadLine()?.Trim();
            Console.Write("Teacher user name: ");
            var username = Console.ReadLine()?.Trim();
            if (!_usernameChecker.IsValid(username))
                Console.WriteLine("Invalid username");

            if (_teacherService.GetByUserName(username) is not null)
                Console.WriteLine("Username already exists");
            Console.Write("teacher password: ");
            var password = Console.ReadLine()?.Trim();
            _teacherService.Create(fullname, username, password);
            Console.WriteLine("Teacher created successfully..please enter");
            Console.ReadLine();

        }

        private void ViewClasses()
        {

            while (true)
            {
                Console.Clear();
                var classes = _classService.GetAll().ToList();
                if (!classes.Any())
                {
                    Console.WriteLine("No classes found..  please enter");
                    Console.ReadLine();
                    return;
                }
                Console.WriteLine("foloowing classes are present in the system");
                foreach (var c in classes)
                {
                    Console.WriteLine($"- {c.Name}");
                }
                Console.WriteLine();
                Console.WriteLine("what do you want to do?");
                Console.WriteLine("1. Edit Class");
                Console.WriteLine("2. Delete Class");
                Console.WriteLine("3. Assign Subject");
                Console.WriteLine("4. Back to Admin Panel");
                Console.Write("Please Select an option: ");

                var opt = Console.ReadLine()?.Trim();
                switch (opt)
                {
                    case "1":
                        EditClass();
                        break;
                    case "2":
                        DeleteClass();
                        break;
                    case "3":
                        assignSubjectToClass();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Invalid choice..please enter");
                        Console.ReadLine();
                        break;
                }

            }
        }

        private void EditClass()
        {
            Console.WriteLine();
            Console.Write("Enter current class name: ");
            var current = Console.ReadLine()?.Trim();
            var cls = _classService.GetByName(current);
            if (cls == null)
            {
                Console.WriteLine("class not found. please enter");
                Console.ReadLine();
                return;
            }
            Console.WriteLine("Enter new class name: ");
            var newName = Console.ReadLine()?.Trim();
            if (!_classChecker.IsValidName(newName))
            {
                Console.WriteLine("Invalid class name.");
                Console.ReadLine();
                return;
            }
            var existing = _classService.GetByName(newName);
            if (existing == null && existing.Id != cls.Id)
            {
                Console.WriteLine("this class name already exists.");
                Console.ReadLine();
                return;
            }
            var updated = _classService.Update(cls.Id, newName);
            Console.WriteLine(updated ? "class updated successfully..please enter" : "failed to update");
            Console.ReadLine();
        }
        private void DeleteClass()
        {
            Console.WriteLine();
            Console.WriteLine("enter class name to delete: ");
            var name = Console.ReadLine()?.Trim();
            var cls = _classService.GetByName(name);
            if (cls == null)
            {
                Console.WriteLine("class not found.please enter");
                Console.ReadLine();
                return;
            }
            var deleted = _classService.Delete(cls.Id);
            Console.WriteLine(deleted ? "class deleted successfully..please enter" : "failed to delete..please enter");
            Console.ReadLine();
        }
        private void assignSubjectToClass()
        {
            Console.WriteLine("please provide information to assign a subject to class");
            Console.Write("class name: ");
            var className = Console.ReadLine()?.Trim();
            var cls = _classService.GetByName(className);
            if (cls == null)
            {
                Console.WriteLine("class not found..please enter");
                Console.ReadLine();
                return;
            }
            Console.Write("subject name: ");
            var subjectName = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(subjectName) || !_subjectChecker.isValidName(subjectName))
            {
                Console.WriteLine("Invalid subject name..please enter");
                Console.ReadLine();
                return;
            }
            var sbj = _subjectService.getByName(subjectName);
            if (sbj == null)
            {
                Console.WriteLine("subject not found.please enter");
                Console.ReadLine();
                return;
            }
            var assigned = _classesSubjectsService.AssignSubjectToClass(cls.Id, sbj.Id);
            Console.WriteLine(assigned ? "subject assigned to a class successfully..please enter" : "failed to assigned a subject to a class");
            Console.ReadLine();
        }

        public void ViewSubjects()
        {
            while (true)
            {
                Console.Clear();
                var subjects = _subjectService.getAll().ToList();
                if (!subjects.Any())
                {
                    Console.WriteLine("No subjects found. Press Enter."); Console.ReadLine(); return;
                }

                Console.WriteLine("Following subjects are present in the system:");
                foreach (var s in subjects) Console.WriteLine($"{s.Name}\n");
                Console.WriteLine("What you want to do?");
                Console.WriteLine("1) Edit subject");
                Console.WriteLine("2) Delete subject");
                Console.WriteLine("3) Assign a teacher");
                Console.WriteLine("4) Back to Admin Panel");
                Console.Write("Please Select an option: ");
                var opt = (Console.ReadLine() ?? string.Empty).Trim();

                switch (opt)
                {
                    case "1":
                        EditSubject();
                        break;
                    case "2":
                        DeleteSubject();
                        break;
                    case "3":
                        AssignTeacherToClassSubject();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Invalid option. Press Enter."); Console.ReadLine();
                        break;
                }
            }
        }

        public void EditSubject()
        {
            Console.WriteLine("please provide information to edit a subject: ");
            Console.Write("current subject name: ");
            var current = Console.ReadLine()?.Trim();
            var sbj = _subjectService.getByName(current);
            if (sbj == null)
            {
                Console.WriteLine("subject not found.please enter");
                Console.ReadLine();
                return;
            }
            Console.WriteLine("new subject name: ");
            var newName = Console.ReadLine()?.Trim();
            if (!_subjectChecker.isValidName(newName))
            {
                Console.WriteLine("Invalid subject name..please enter");
                Console.ReadLine();
                return;
            }
            var newSbj = _subjectService.getByName(newName);
            if (newSbj is not null && newSbj.Id != sbj.Id)
            {
                Console.WriteLine("this subject name already exists..please enter");
                Console.ReadLine();
                return;
            }
            var updated = _subjectService.Update(sbj.Id, newName);
            Console.WriteLine(updated ? "subject updated successfully..please enter" : "failed to update subject.please enter");
            Console.ReadLine();
        }

        public void DeleteSubject()
        {
            Console.WriteLine("please provide information to delete subject: ");
            Console.Write("subject name: ");
            var subjectName = Console.ReadLine()?.Trim();
            var subject = _subjectService.getByName(subjectName);
            if (subject == null)
            {
                Console.WriteLine("No subject found..please enter");
                Console.ReadLine();
                return;
            }
            var deleted = _subjectService.Delete(subject.Id);
            Console.WriteLine(deleted ? "subject deleted successfully..please enter" : "failed to delete subject..please enter");
            Console.ReadLine();
        }

        public void AssignTeacherToClassSubject()
        {
            Console.WriteLine();
            Console.WriteLine("Provide following information to assign a teacher:");
            Console.Write("Class name: ");
            var className = Console.ReadLine()?.Trim();
            var cls = _classService.GetByName(className);
            if (cls == null)
            {
                Console.WriteLine("class not found..please enter");
                Console.ReadLine();
                return;
            }
            Console.Write("subject name: ");
            var sbjName = Console.ReadLine()?.Trim();
            var sbj = _subjectService.getByName(sbjName);
            if (sbj == null)
            {
                Console.WriteLine("subject not found..please enter");
                Console.ReadLine();
                return;
            }
            Console.Write("Teacher username: ");
            var teacherUserName = Console.ReadLine()?.Trim();
            var teacher = _teacherService.GetByUserName(teacherUserName);
            var assignedTeacher = _classesSubjectsService.assignteacher(teacher.Id, cls.Id, sbj.Id);
            Console.WriteLine(assignedTeacher ? "Teacher assigned successfully please enter" : "failed to Assign Teacher To a Class Subject");
            Console.ReadLine();
        }

        public void ViewTeachers()
        {
            Console.Clear();
            var teachers = _teacherService.GetAll().ToList();
            if (!teachers.Any())
            {
                Console.WriteLine("no teachers found..please enter");
                Console.ReadLine();
                return;
            }
            Console.WriteLine("teachers: ");
            foreach (var t in teachers)
            {
                Console.WriteLine($"- {t.FullName} [Username: {t.Username}]");
            }
            Console.ReadLine();
        }



    }
}


