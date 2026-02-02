using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class ItemRequest : DbEntity
    {
        [Required]
        public string ItemId { get; set; }
        public Item Item { get; set; }

        public string Description { get; set; }

        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }

        //public double QuantityUOM { get; set; }
        public double QuantityDesired { get; set; }
    }
}
