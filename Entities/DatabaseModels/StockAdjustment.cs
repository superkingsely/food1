using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System;

namespace Entities.DatabaseModels
{
    public class StockAdjustment : DbEntity
    {
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        [Required]
        public string StockTakeId { get; set; }
        public StockTake StockTake { get; set; }

        public string Reason { get; set; }
    }
}
