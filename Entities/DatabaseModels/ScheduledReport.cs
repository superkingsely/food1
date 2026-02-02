using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ScheduledReport : DbEntity
    {
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        [Required]
        public string Name { get; set; }

        public int Frequency { get; set; }
        public FrequencyType FrequencyType { get; set; }

        public DateTime? SendTime { get; set; }
        public DayOfWeek? SendDay { get; set; }

        public bool SendEmpty { get; set; }

        public ReportFileFormat ReportFileFormat { get; set; }

        public List<string> EmailAddresses { get; set; }

        [Required]
        public string CronName { get; set; }

        public ReportType ReportType { get; set; }

        public int DaysBefore { get; set; }
        public int DaysAfter { get; set; }

        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }

        // public string DistributorId { get; set; }
        // public Distributor Distributor { get; set; }
    }

    // public enum FrequencyType
    // {
    //     Days, Weeks
    // }
    // public enum ReportFileFormat
    // {
    //     PDF, Excel
    // }
    // public enum ReportType
    // {
    //     BoxOfficePerformance, DistributorsByRevenueCenter
    // }
}
