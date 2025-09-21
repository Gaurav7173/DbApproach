using System;
using System.Collections.Generic;

namespace DbApproach.Models
{
    public partial class Student
    {
        public long Id { get; set; }
        public string StudentName { get; set; } = null!;
        public string StudentGender { get; set; } = null!;
        public long Age { get; set; }
        public long Standard { get; set; }
    }
}
