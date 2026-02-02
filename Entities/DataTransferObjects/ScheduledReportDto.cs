using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddScheduledReportDto
    {
        [Required]
        public string Name { get; set; }
        public string RestaurantId { get; set; }

        public int Frequency { get; set; }
        public FrequencyType FrequencyType { get; set; }

        public DateTime? SendTime { get; set; }
        public DayOfWeek? SendDay { get; set; }

        public bool SendEmpty { get; set; }

        public ReportFileFormat ReportFileFormat { get; set; }
        public ReportType ReportType { get; set; }

        public int DaysBefore { get; set; }
        public int DaysAfter { get; set; }

        public string RevenueCenterId { get; set; }
        public List<string> EmailAddresses { get; set; }
    }
    public class GetScheduledReportDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Frequency { get; set; }
        public string FrequencyType { get; set; }
        public DateTime? SendTime { get; set; }
        public string SendDay { get; set; }
        public bool SendEmpty { get; set; }
        public string ReportFileFormat { get; set; }
        public string ReportType { get; set; }
        public List<string> EmailAddresses { get; set; }
        public int DaysBefore { get; set; }
        public int DaysAfter { get; set; }
        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
    }
    public class UpdateScheduledReportDto
    {
        [Required]
        public string Name { get; set; }

        public int Frequency { get; set; }
        public FrequencyType FrequencyType { get; set; }

        public DateTime? SendTime { get; set; }
        public DayOfWeek? SendDay { get; set; }

        public bool SendEmpty { get; set; }

        public ReportFileFormat ReportFileFormat { get; set; }
        public ReportType ReportType { get; set; }

        public List<string> EmailAddresses { get; set; }
        public int DaysBefore { get; set; }
        public int DaysAfter { get; set; }
        public string RevenueCenterId { get; set; }

    }
}
