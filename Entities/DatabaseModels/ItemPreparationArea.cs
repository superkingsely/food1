using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ItemPreparationArea : DbEntity
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }
        public string PrinterIp { get; set; }
    }
}
