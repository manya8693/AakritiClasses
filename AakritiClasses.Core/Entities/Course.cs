using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AakritiClasses.Core.Entities
{
    public class Course
    {
        public int Id { get; set; }
        public string ? ClassGroup { get; set; } // 1–5, 6–8, 9–10
        public string ? Subject { get; set; }
        public string ? FocusAreas { get; set; }
        public string ? TeachingMethod { get; set; }
    }
}
