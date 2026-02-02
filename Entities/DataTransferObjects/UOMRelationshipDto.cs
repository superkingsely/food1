using System;
using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects
{
    public class CreateUOMRelationshipDto
    {
        [Required]
        public string UnitOfMeasurementId { get; set; }
        public string BaseUnit { get; set; }
        public string RestaurantId { get; set; }
        public string UnitTwoId { get; set; }

        public double Ratio { get; set; }
    }
    public class GetUOMRelationshipDto
    {
        public string Id { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public string UnitOfMeasurement { get; set; }
        public string UnitTwoId { get; set; }
        public string UnitTwo { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string BaseUnit { get; set; }
        public double Ratio { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateModified { get; set; }
        public bool IsActive {get; set;}
    }
    public class UpdateUOMRelationshipDto
    {
        //[Required]
        public string UnitOfMeasurementId { get; set; }
        //public string BaseUnit { get; set; }

        // [Required]
        public string UnitTwoId { get; set; }

        // [Required]
        // public string Relationship { get; set; }

        [Required]
        public double Ratio { get; set; }
    }
}
