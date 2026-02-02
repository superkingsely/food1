using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects
{
    public class CreateItemComponentDto
    {
        [Required]
        public string ItemId { get; set; }
        [Required]
        public string UnitOfMeasurementId { get; set; }
        public double Quantity { get; set; }
        public int Unit { get; set; }
        public decimal Cost { get; set; }
    }

    public class CreateRecipeItemComponentDto
    {
        [Required]
        public string ItemId { get; set; }
        [Required]
        public string UnitOfMeasurementId { get; set; }
        public double Quantity { get; set; }
        public int Unit { get; set; }
    }

    public class GetItemComponentDto
    {
        public string Id { get; set; }
        public string ItemId { get; set; }
        public string Item { get; set; }
        public string ItemGroup { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public string UnitOfMeasurement { get; set; }
        public double Quantity { get; set; }
        public int Unit { get; set; }
        public decimal Cost { get; set; }

    }
    public class UpdateItemComponentDto
    {
        public string Id { get; set; }
        [Required]
        public string ItemId { get; set; }
        [Required]
        public string UnitOfMeasurementId { get; set; }
        public double Quantity { get; set; }
        public int Unit { get; set; }
    }
}
