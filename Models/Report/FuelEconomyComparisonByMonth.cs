namespace CarCareTracker.Models
{
    public class FuelEconomyComparisonByMonth
    {
        public List<CostForVehicleByMonth> CalculatedData { get; set; } = new List<CostForVehicleByMonth>();
        public List<CostForVehicleByMonth> ReportedData { get; set; } = new List<CostForVehicleByMonth>();
        public string Unit { get; set; } = string.Empty;
    }
}
