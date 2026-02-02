using Entities.NonDbModels;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class Table : DbEntity
    {
        public string Name { get; set; }
        public int TableNumber { get; set; }

        [Required]
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }
        public TableStatus TableStatus { get; set; }
        public int NumberOfGuests { get; set; } 
    }

}
