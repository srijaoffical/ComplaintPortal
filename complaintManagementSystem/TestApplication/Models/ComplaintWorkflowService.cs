using System.Collections.Generic;

namespace TestApplication.Models
{
    public class ComplaintWorkflowService
    {
        public bool CanTransition(ComplaintStatus currentStatus, ComplaintStatus nextStatus)
        {
            if (currentStatus == nextStatus)
            {
                return true;
            }

            var transitions = new Dictionary<ComplaintStatus, IList<ComplaintStatus>>
            {
                { ComplaintStatus.Registered, new List<ComplaintStatus> { ComplaintStatus.InProgress, ComplaintStatus.Resolved, ComplaintStatus.Closed } },
                { ComplaintStatus.InProgress, new List<ComplaintStatus> { ComplaintStatus.Resolved, ComplaintStatus.Closed } },
                { ComplaintStatus.Resolved, new List<ComplaintStatus> { ComplaintStatus.Closed, ComplaintStatus.InProgress } },
                { ComplaintStatus.Closed, new List<ComplaintStatus>() }
            };

            return transitions.ContainsKey(currentStatus) && transitions[currentStatus].Contains(nextStatus);
        }
    }
}
