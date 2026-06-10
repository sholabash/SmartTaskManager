using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartTaskManager.Domain.Interfaces
{
    public interface IAiService
    {
        Task<AiAnalysisResult> AnalyzeTaskAsync(string title, string description);
    }

    public record AiAnalysisResult(string SuggestedPriority, string Suggestions);
}
