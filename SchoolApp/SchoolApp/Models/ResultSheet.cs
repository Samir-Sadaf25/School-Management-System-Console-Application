using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Models
{
    public class ResultSheet
    {
        public int Id { get; set; }
        public int ClassRoomId { get; set; }
        public ClassRoom ClassRoom { get; set; }
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
        public string StudentName { get; set; }

        public double? FirstTerm { get; set; }
        public double? MidTerm { get; set; }
        public double? FinalTerm { get; set; }
    }
}
