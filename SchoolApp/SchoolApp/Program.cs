using SchoolApp.Data;
using SchoolApp.Models;
using SchoolApp.Panels;
using SchoolApp.Services;
using SchoolApp.Utilities;

using var db = new AppDbContext();
Console.WriteLine("Ensuring database exists and seeded data are available.");
db.Database.EnsureCreated();
SeedDevelopmentUsers(db);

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

static void SeedDevelopmentUsers(AppDbContext db)
{
    if (db.Users.Any())
        return;

    var adminPassword = Environment.GetEnvironmentVariable("SCHOOLAPP_ADMIN_PASSWORD");
    var teacherPassword = Environment.GetEnvironmentVariable("SCHOOLAPP_TEACHER_PASSWORD");

    if (string.IsNullOrWhiteSpace(adminPassword) || string.IsNullOrWhiteSpace(teacherPassword))
    {
        throw new InvalidOperationException(
            "Set SCHOOLAPP_ADMIN_PASSWORD and SCHOOLAPP_TEACHER_PASSWORD before starting the application.");
    }

    db.Users.AddRange(
        new User
        {
            Username = "admin",
            Password = adminPassword,
            FullName = "Admin User",
            UserType = UserType.Admin
        },
        new User
        {
            Username = "teacher1",
            Password = teacherPassword,
            FullName = "Teacher One",
            UserType = UserType.Teacher
        });

    db.SaveChanges();
}
