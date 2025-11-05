using SchoolApp.Data;
using SchoolApp.Models;
using SchoolApp.Panels;
using SchoolApp.Services;
using SchoolApp.Utilities;

using var db = new AppDbContext();
Console.WriteLine("Ensuring database exists and seeded data are available.");
db.Database.EnsureCreated();

Console.Write("Username: ");
var username = Console.ReadLine();

Console.Write("Password: ");
var password = Console.ReadLine();

var user = db.Users.SingleOrDefault(u => u.Username == username);
if (user == null)
{
    Console.WriteLine("User not found.");
    return;
}
if (user.Password != password)
{
    Console.WriteLine("Invalid credentials");
    return;
}

Console.WriteLine($"Welcome {user.FullName}, Role: {user.UserType}");

var classService = new ClassService(db);
var subjectService = new SubjectService(db);
var teacherService = new TeacherService(db);
var classesSubjectsService = new ClassesSubjectsService(db);
var resultSheetService = new ResultSheetService(db);

var classChecker = new ClassChecker();
var subjectChecker = new SubjectChecker();
var usernameChecker = new UsernameChecker();

if (user.UserType == UserType.Admin)
{
    var adminPanel = new AdminPanel(
        classService,
        subjectService,
        teacherService,
        classesSubjectsService,
        classChecker,
        subjectChecker,
        usernameChecker);

    adminPanel.Run(user);
}

else if (user.UserType == UserType.Teacher)
{
    var teacherPanel = new TeacherPanel(
        classesSubjectsService,
        classService,
        subjectService,
        resultSheetService,user);

    teacherPanel.Run();
}

else
{
    Console.WriteLine("Logged in user is not an admin or teacher");
}
