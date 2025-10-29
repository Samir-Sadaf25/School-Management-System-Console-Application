using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Models
{
    public enum Term { First = 1, Mid = 2, Final = 3 }
    public class Grade
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; } //each grade belongs to one student
        public int SubjectId { get; set; }
        public Subject Subject { get; set; } //each grade references a subject
        public Term Term { get; set; }
        public double Score { get; set; }
        public int? TeacherId { get; set; }
        public User Teacher { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
