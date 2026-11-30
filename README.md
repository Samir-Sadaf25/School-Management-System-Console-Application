# School Management System Console Application

A role-based C# console application for managing classes, subjects, teachers, and term-based student results.

## Features

### Administrator

- Create, view, rename, and delete classes.
- Create, view, rename, and delete subjects.
- Assign subjects to classes.
- Create and view teacher accounts.
- Assign teachers to class-subject combinations.

### Teacher

- View grades for an assigned class and subject.
- View a student's results in an assigned class.
- Add or remove student names from result sheets.
- Enter 1st-term, mid-term, and final scores from 0.00 to 5.00.
- Access only classes and subjects assigned to the signed-in teacher.

### Authentication

- Username/password login.
- Admin and teacher roles.
- Development accounts seeded by the application.
- Passwords are currently stored and compared as plain text. BCrypt is not implemented.

## Technologies

- C#
- .NET 9
- Entity Framework Core 9.0.10
- Microsoft SQL Server / SQL Server Express

## Project Structure

~~~text
SchoolApp/
├── SchoolApp.sln
└── SchoolApp/
    ├── Data/          # EF Core DbContext
    ├── Migrations/    # EF Core migrations
    ├── Models/        # Users, classes, subjects, assignments, and results
    ├── Panels/        # Admin and teacher console menus
    ├── Services/      # Application and database operations
    ├── Utilities/     # Input validation helpers
    ├── Program.cs
    └── SchoolApp.csproj
~~~

## Database

The application uses SQL Server and defines these main tables:

- Users
- ClassRooms
- Subjects
- Teachers — teacher/class/subject assignments
- ClassSubjects — subject assignments to classes
- ResultSheets — student names and 1st, mid, and final scores

Student and Grade entities also exist in the model and migrations, but the current teacher menus use ResultSheets and store student names directly.

The connection string is currently hard-coded in Data/AppDbContext.cs and targets SQL Server Express with database name SchoolApp. Update it for your own environment, and do not commit real database credentials.

At startup, Program.cs calls Database.EnsureCreated(). EF Core migrations are also included in the repository.

## Setup

### Prerequisites

- .NET 9 SDK
- SQL Server or SQL Server Express
- A SQL Server login with access to the configured database

### Clone and run

~~~bash
git clone https://github.com/Samir-Sadaf25/School-Management-System-Console-Application.git
cd School-Management-System-Console-Application
dotnet restore SchoolApp/SchoolApp.sln
dotnet build SchoolApp/SchoolApp.sln
dotnet run --project SchoolApp/SchoolApp/SchoolApp.csproj
~~~

### Development accounts

| Role | Username | Password |
| --- | --- | --- |
| Administrator | admin | REPLACE_WITH_ADMIN_PASSWORD |
| Teacher | teacher1 | REPLACE_WITH_TEACHER_PASSWORD |

Change these credentials before using the application beyond local demonstration.

## Typical Workflow

1. Sign in as an administrator.
2. Create classes and subjects.
3. Assign subjects to classes.
4. Create teachers and assign them to class-subject combinations.
5. Sign in as an assigned teacher.
6. Add student names and enter or view results.

## Known Limitations

- Passwords are not hashed.
- The connection string and seed credentials are in source code.
- Console password input is visible while typing.
- There is no automated test project.
- Several nullable-reference warnings remain during build.

## Future Improvements

- Move database credentials to configuration or environment variables.
- Add password hashing and hidden console password input.
- Use a Student foreign key instead of storing only StudentName in result sheets.
- Choose one canonical grading model instead of maintaining both Grade and ResultSheet.
- Add automated tests and improve input validation.

## License

No license is currently included. Add one if you want to define how others may reuse the project.

