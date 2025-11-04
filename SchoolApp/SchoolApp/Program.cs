using SchoolApp.Data;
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
if (user.Password != password)
{
    Console.WriteLine("Invalid credentials");
    return;
}

if (string.Equals(user.UserType.ToString(), "Admin", StringComparison.OrdinalIgnoreCase))
{
    var classService = new ClassService(db);
    var subjectService = new SubjectService(db);
    var teacherService = new TeacherService(db);
    var classesSubjectsService = new ClassesSubjectsService(db);
    
    var classChecker = new ClassChecker();
    var subjectChecker = new SubjectChecker();
    var usernameChecker = new UsernameChecker();

    // Create AdminPanel instance and run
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
else
{
    Console.WriteLine("Logged in user is not an admin. Other panels are not wired yet.");
}
