using System;
using System.Collections.Generic;

namespace DbApproach.Models
{
    public partial class Employee
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Designation { get; set; }
        public long? Salery { get; set; }
    }
}
