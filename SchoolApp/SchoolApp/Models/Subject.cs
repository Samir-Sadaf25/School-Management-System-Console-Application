using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Models
{
    public class Subject
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public List<TeacherAssignment> TeacherAssignments { get; set; } = new List<TeacherAssignment>(); //each Subject can be assigned to many teachers across classes.
        public List<Grade> Grades { get; set; } = new List<Grade>(); //a subject has many grade entries
    }
}
