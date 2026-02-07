using SuiviProPlus.Models.Entities;

namespace SuiviProPlus.Models.ViewModels
{
    public class DashboardViewModel
    {
        public decimal TotalDepensesMois { get; set; }
        public decimal TotalRevenusMois { get; set; }
        public decimal SoldeTotal { get; set; }
        public int BudgetsDepassesCount { get; set; }

        public List<Depense> DernieresDepenses { get; set; } = new List<Depense>();
        
        // Data for Charts
        public List<string> ChartLabels { get; set; } = new List<string>();
        public List<decimal> ChartDataDepenses { get; set; } = new List<decimal>();
        public List<decimal> ChartDataRevenus { get; set; } = new List<decimal>();

        public List<string> PieLabels { get; set; } = new List<string>();
        public List<decimal> PieData { get; set; } = new List<decimal>();
    }
}
