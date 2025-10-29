using SchoolApp.Data;

using var db = new AppDbContext();
Console.WriteLine("Attempting to ensure DB and seeded users exist.");
db.Database.EnsureCreated();

Console.Write("Username: ");
var username = Console.ReadLine();

Console.Write("Password: ");
var password = Console.ReadLine();

var user = db.Users.SingleOrDefault(u => u.Username == username);
if ( user.Password != password)
{
    Console.WriteLine("Invalid credentials");
    return;
}

Console.WriteLine($"Welcome {user.FullName}, Role: {user.UserType}");

