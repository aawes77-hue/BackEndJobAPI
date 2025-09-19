using System;

namespace BackEndJobAPI.Models
{
    public class Job
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } // Pending, In Progress, Completed
        public string AssignedTo { get; set; }
        public DateTime? Deadline { get; set; }
    }
}
