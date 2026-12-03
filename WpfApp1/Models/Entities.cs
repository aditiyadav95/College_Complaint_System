using System;

namespace CollegeComplaintSystem.Models
{
    public class Student
    {
        public string StudentID { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
    }

    public class Admin
    {
        public int AdminID { get; set; }
        public string AdminName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class Complaint
    {
        public string ComplaintID { get; set; } = string.Empty;
        public string StudentID { get; set; } = string.Empty;
        public int? AdminID { get; set; }
        public string ComplaintCategory { get; set; } = string.Empty;
        public string ComplaintTitle { get; set; } = string.Empty;
        public string ComplaintDescription { get; set; } = string.Empty;
        public string ComplaintStatus { get; set; } = "Pending";
        public string AdminRemarks { get; set; } = string.Empty;
        public bool StudentConfirmation { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}