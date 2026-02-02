using System;
using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects
{
    public class CreateItemRequestDto
    {
        [Required]
        public string ItemId { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string UnitOfMeasurementId { get; set; }
        // [Required]
        // public int QuantityUOM { get; set; }
        [Required]
        public double QuantityDesired { get; set; }
    }

    public class UpdateItemRequestDto
    {
        //public string Id { get; set; }
        [Required]
        public string ItemId { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string UnitOfMeasurementId { get; set; }
        // [Required]
        // public int QuantityUOM { get; set; }
        [Required]
        public double QuantityDesired { get; set; }
    }

    public class GetItemRequestDto
    {
        public string Id { get; set; }
        public string ItemId { get; set; }
        public string Item { get; set; }
        public string Description { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public string UnitOfMeasurement { get; set; }
        //public double QuantityUOM { get; set; }
        public double QuantityDesired { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
