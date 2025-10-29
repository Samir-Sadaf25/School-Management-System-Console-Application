using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Models
{
    public class ClassRoom
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Student> Students { get; set; } = new List<Student>(); //a class contains many students
        public List<TeacherAssignment> TeacherAssignments { get; set; } = new List<TeacherAssignment>(); //ClassRoom can have many assignments.

    }
}
