namespace CarCareTracker.Models
{
    public class GasRecordViewModel
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public int MonthId { get; set; }
        public string Date { get; set; } = string.Empty;
        /// <summary>
        /// American moment
        /// </summary>
        public int Mileage { get; set; }
        /// <summary>
        /// Wtf is a kilometer?
        /// </summary>
        public decimal Gallons { get; set; }
        public decimal Cost { get; set; }
        public int DeltaMileage { get; set; }
        public decimal AverageSpeed { get; set; }
        public decimal TimeSpentDriving { get { return AverageSpeed > 0 ? DeltaMileage / AverageSpeed : 0; } }
        public decimal MilesPerGallon { get; set; }
        public decimal ReportedFuelEconomy { get; set; }
        public decimal FuelEconomyDelta { get { return (ReportedFuelEconomy > 0 && MilesPerGallon > 0) ? ReportedFuelEconomy - MilesPerGallon : 0; } }
        public decimal CostPerGallon { get; set; }
        public bool IsFillToFull { get; set; }
        public bool MissedFuelUp { get; set; }
        public int StartingSoc { get; set; }
        public int EndingSoc { get; set; }
        public string Notes { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new List<string>();
        public List<ExtraField> ExtraFields { get; set; } = new List<ExtraField>();
        public List<UploadedFiles> Files { get; set; } = new List<UploadedFiles>();
        public bool IncludeInAverage { get { return MilesPerGallon > 0 || (!IsFillToFull && !MissedFuelUp) || (Mileage == default && !MissedFuelUp); } }
    }
}
