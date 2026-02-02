using Entities.NonDbModels;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class Transformation : DbEntity
    {
       //public string Name { get; set; }
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        public string TRID { get; set; }

        [Required]
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }

        [Required]
        public string RecipeId { get; set;}
        public Item Recipe { get; set;}

        [Required]
        public string StoreLocationId { get; set; }
        public StoreLocation StoreLocation { get; set; }

        public string UserId { get; set; }
        public BaseUser User { get; set; }
        
        public string ApprovedById { get; set; }
        public BaseUser ApprovedBy { get; set; }

        //Total Transformation Cost
        public double Cost { get; set; }

        // Total Quantity after transformation       
        public double QuantityTransformed { get; set; }

        //Inventory Unit of Measurement
        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }

        public double WasteQuantity { get; set; }
        
        public List<ItemTransformation> Items { get; set; }

        public string Status { get; set;} 
        public DateTime DateAccepted { get; set; }

       
    }

    public enum TransStatus 
    {
        Draft,
        Open, 
        Completed,
        Pending,
        Rejected

    }

}
