using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Models
{
     public class ResultRowDto
    {
        public string StudentName { get; set; }
        public int SubjectId { get; set; } // optional for student view
        public double? FirstTerm { get; set; }
        public double? MidTerm { get; set; }
        public double? FinalTerm { get; set; }
    }
}
