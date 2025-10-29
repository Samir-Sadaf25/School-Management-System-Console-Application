using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Models
{
    public class Student
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public string RollNumber { get; set; }
        public int ClassRoomId { get; set; }
        public ClassRoom ClassRoom { get; set; } //each student belongs to a single class
        public List<Grade> Grades { get; set; } = new List<Grade>(); //a student can have multiple grade records over terms and subjects
    }
}
