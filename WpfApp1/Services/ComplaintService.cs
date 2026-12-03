using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using CollegeComplaintSystem.Models;

namespace CollegeComplaintSystem.Services
{
    public class ComplaintService
    {
        private readonly string _connStr = @"Server=localhost;Database=CollegeComplaintDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public Student? AuthenticateStudent(string studentId, string password)
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();
            var cmd = new SqlCommand("SELECT StudentID, StudentName, Email, Department FROM Students WHERE StudentID=@id AND PasswordHash=@pwd", conn);
            cmd.Parameters.AddWithValue("@id", studentId);
            cmd.Parameters.AddWithValue("@pwd", password);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Student
                {
                    StudentID = reader["StudentID"].ToString()!,
                    StudentName = reader["StudentName"].ToString()!,
                    Email = reader["Email"].ToString()!,
                    Department = reader["Department"].ToString()!
                };
            }
            return null;
        }

        public Admin? AuthenticateAdmin(string username, string password)
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();
            var cmd = new SqlCommand("SELECT AdminID, AdminName, Username, Role FROM Admins WHERE Username=@user AND PasswordHash=@pwd", conn);
            cmd.Parameters.AddWithValue("@user", username);
            cmd.Parameters.AddWithValue("@pwd", password);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Admin
                {
                    AdminID = Convert.ToInt32(reader["AdminID"]),
                    AdminName = reader["AdminName"].ToString()!,
                    Username = reader["Username"].ToString()!,
                    Role = reader["Role"].ToString()!
                };
            }
            return null;
        }

        public string RegisterComplaint(string studentId, string category, string title, string description)
        {
            string complaintId = $"CMP-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";
            using var conn = new SqlConnection(_connStr);
            conn.Open();
            var cmd = new SqlCommand(@"
                INSERT INTO Complaints (ComplaintID, StudentID, ComplaintCategory, ComplaintTitle, ComplaintDescription, ComplaintStatus)
                VALUES (@cid, @sid, @cat, @title, @desc, 'Pending')", conn);

            cmd.Parameters.AddWithValue("@cid", complaintId);
            cmd.Parameters.AddWithValue("@sid", studentId);
            cmd.Parameters.AddWithValue("@cat", category);
            cmd.Parameters.AddWithValue("@title", title);
            cmd.Parameters.AddWithValue("@desc", description);
            cmd.ExecuteNonQuery();

            return complaintId;
        }

        public List<Complaint> GetComplaintsByStudent(string studentId)
        {
            var list = new List<Complaint>();
            using var conn = new SqlConnection(_connStr);
            conn.Open();
            var cmd = new SqlCommand("SELECT * FROM Complaints WHERE StudentID=@sid ORDER BY CreatedAt DESC", conn);
            cmd.Parameters.AddWithValue("@sid", studentId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(MapComplaint(reader));
            return list;
        }

        public Complaint? GetComplaintById(string complaintId, string studentId)
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();
            var cmd = new SqlCommand("SELECT * FROM Complaints WHERE ComplaintID=@cid AND StudentID=@sid", conn);
            cmd.Parameters.AddWithValue("@cid", complaintId);
            cmd.Parameters.AddWithValue("@sid", studentId);

            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapComplaint(reader) : null;
        }

        public List<Complaint> GetAllComplaints(string searchTerm = "")
        {
            var list = new List<Complaint>();
            using var conn = new SqlConnection(_connStr);
            conn.Open();
            var cmd = new SqlCommand(@"
                SELECT * FROM Complaints 
                WHERE ComplaintID LIKE @q OR ComplaintTitle LIKE @q OR StudentID LIKE @q OR ComplaintStatus LIKE @q
                ORDER BY CreatedAt DESC", conn);
            cmd.Parameters.AddWithValue("@q", $"%{searchTerm}%");

            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(MapComplaint(reader));
            return list;
        }

        public void UpdateComplaintStatus(string complaintId, int adminId, string status, string remarks)
        {
            // Enforce rule: Admin can set Pending, In Progress, or Resolved — never Closed directly
            if (status == "Closed") throw new InvalidOperationException("Only students can verify and close a resolved complaint.");

            using var conn = new SqlConnection(_connStr);
            conn.Open();
            var cmd = new SqlCommand(@"
                UPDATE Complaints 
                SET ComplaintStatus=@status, AdminRemarks=@remarks, AdminID=@aid, UpdatedAt=GETDATE()
                WHERE ComplaintID=@cid", conn);

            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@remarks", remarks);
            cmd.Parameters.AddWithValue("@aid", adminId);
            cmd.Parameters.AddWithValue("@cid", complaintId);
            cmd.ExecuteNonQuery();
        }

        public bool ConfirmComplaintClosure(string complaintId, string studentId)
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();
            var cmd = new SqlCommand(@"
                UPDATE Complaints 
                SET ComplaintStatus='Closed', StudentConfirmation=1, UpdatedAt=GETDATE()
                WHERE ComplaintID=@cid AND StudentID=@sid AND ComplaintStatus='Resolved'", conn);

            cmd.Parameters.AddWithValue("@cid", complaintId);
            cmd.Parameters.AddWithValue("@sid", studentId);
            return cmd.ExecuteNonQuery() > 0;
        }

        private Complaint MapComplaint(SqlDataReader r) => new Complaint
        {
            ComplaintID = r["ComplaintID"].ToString()!,
            StudentID = r["StudentID"].ToString()!,
            AdminID = r["AdminID"] == DBNull.Value ? null : Convert.ToInt32(r["AdminID"]),
            ComplaintCategory = r["ComplaintCategory"].ToString()!,
            ComplaintTitle = r["ComplaintTitle"].ToString()!,
            ComplaintDescription = r["ComplaintDescription"].ToString()!,
            ComplaintStatus = r["ComplaintStatus"].ToString()!,
            AdminRemarks = r["AdminRemarks"] == DBNull.Value ? "No remarks yet." : r["AdminRemarks"].ToString()!,
            StudentConfirmation = Convert.ToBoolean(r["StudentConfirmation"]),
            CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
            UpdatedAt = Convert.ToDateTime(r["UpdatedAt"])
        };
    }
}