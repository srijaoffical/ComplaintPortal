using System;
using System.Collections.Generic;
using System.Linq;

namespace TestApplication.Models
{
    public static class MockDataStore
    {
        private static readonly object SyncRoot = new object();
        private static bool _initialized;

        public static List<User> Users { get; private set; } = new List<User>();
        public static List<Complaint> Complaints { get; private set; } = new List<Complaint>();
        public static Dictionary<int, string> Departments { get; private set; } = new Dictionary<int, string>();
        public static Dictionary<int, string> Categories { get; private set; } = new Dictionary<int, string>();

        public static void Initialize()
        {
            lock (SyncRoot)
            {
                if (_initialized)
                {
                    return;
                }

                Departments = new Dictionary<int, string>
                {
                    { 1, "IT Services" },
                    { 2, "Maintenance" },
                    { 3, "Human Resources" },
                    { 4, "Administration" }
                };

                Categories = new Dictionary<int, string>
                {
                    { 1, "Software/Application" },
                    { 2, "Hardware/Network" },
                    { 3, "Facility/Maintenance" },
                    { 4, "HR/Employee Services" }
                };

                Users = new List<User>
                {
                    new User { UserId = 1, Name = "Asha Verma", Email = "asha.verma@iffco.local", Role = UserRole.Complainant, DepartmentId = 4 },
                    new User { UserId = 2, Name = "Rohit Menon", Email = "rohit.menon@iffco.local", Role = UserRole.Resolver, DepartmentId = 1 },
                    new User { UserId = 3, Name = "Neha Kapoor", Email = "neha.kapoor@iffco.local", Role = UserRole.Admin, DepartmentId = 4 },
                    new User { UserId = 4, Name = "Sanjay Rao", Email = "sanjay.rao@iffco.local", Role = UserRole.Resolver, DepartmentId = 2 }
                };

                Complaints = new List<Complaint>
                {
                    new Complaint { ComplaintId = 1001, Title = "Unable to access internal portal", Description = "Portal login fails after password reset.", CategoryId = 1, DepartmentId = 1, Status = ComplaintStatus.Registered, CreatedDate = DateTime.Today.AddDays(-3), RaisedByUserId = 1 },
                    new Complaint { ComplaintId = 1002, Title = "Printer not responding", Description = "Accounts floor printer is offline and blocking daily invoice printing.", CategoryId = 2, DepartmentId = 1, Status = ComplaintStatus.InProgress, CreatedDate = DateTime.Today.AddDays(-2), RaisedByUserId = 1 },
                    new Complaint { ComplaintId = 1003, Title = "Conference room AC issue", Description = "AC cooling is weak in the main meeting room.", CategoryId = 3, DepartmentId = 2, Status = ComplaintStatus.Resolved, CreatedDate = DateTime.Today.AddDays(-7), RaisedByUserId = 3 },
                    new Complaint { ComplaintId = 1004, Title = "ID card correction request", Description = "Employee department name needs correction on ID card.", CategoryId = 4, DepartmentId = 3, Status = ComplaintStatus.Closed, CreatedDate = DateTime.Today.AddDays(-10), RaisedByUserId = 1 }
                };

                _initialized = true;
            }
        }

        public static int NextUserId()
        {
            return Users.Any() ? Users.Max(user => user.UserId) + 1 : 1;
        }

        public static int NextComplaintId()
        {
            return Complaints.Any() ? Complaints.Max(complaint => complaint.ComplaintId) + 1 : 1001;
        }
    }
}
