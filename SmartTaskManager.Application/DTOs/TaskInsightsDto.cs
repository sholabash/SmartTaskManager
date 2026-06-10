using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartTaskManager.Application.DTOs
{
    public class TaskInsightsDto
    {
        public int TotalTasks { get; set; }
        public int Completed { get; set; }
        public int Pending { get; set; }
        public int HighPriorityPending { get; set; }
        public double CompletionRate { get; set; }
        public Dictionary<string, int> PriorityDistribution { get; set; } = new();
    }
}
