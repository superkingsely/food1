using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ScheduledReportCron : DbEntity
    {
        [Required]
        public string ScheduledReportCronManagerId { get; set; }
        public ScheduledReportCronManager ScheduledReportCronManager { get; set; }

        [Required]
        public string ScheduledReportId { get; set; }
        public ScheduledReport ScheduledReport { get; set; }

        public DateTime? LastExecution { get; set; }
    }

    public class ScheduledReportCronManager : DbEntity
    {
        public string CronExpression { get; set; }

        public string CronName { get; set; }

        public List<ScheduledReportCron> ScheduledReportCrons { get; set; }
    }
}
