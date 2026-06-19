using System.Collections.Generic;

namespace TestApplication.Models
{
    public class DashboardViewModel
    {
        public User CurrentUser { get; set; }
        public IList<Complaint> Complaints { get; set; }
        public int RegisteredCount { get; set; }
        public int InProgressCount { get; set; }
        public int ResolvedCount { get; set; }
        public int ClosedCount { get; set; }
    }
}
