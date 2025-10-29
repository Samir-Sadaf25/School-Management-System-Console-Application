using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Models
{
    public class TeacherAssignment
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public User Teacher {  get; set; }
        public int ClassRoomId { get; set; }
        public ClassRoom ClassRoom { get; set; }
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
    }
}
