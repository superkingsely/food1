using System;
using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects
{
        public class AddUnitOfMeasurementDto
        {
            [Required]
            public string Name { get; set; }
            public string UnitCode { get; set; }
            public string Category { get; set; }
            public string RestaurantId { get; set; }
        }

        public class GetUnitOfMeasurementDto
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public string UnitCode { get; set; }
            public string Category { get; set; }
            public string RestaurantId { get; set; }
            public string Restaurant { get; set; }
            public bool IsActive { get; set; }
            public DateTime DateCreated { get; set; }
            //public DateTime DateModified { get; set; }
        }
        
        public class UpdateUnitOfMeasurementDto
        {
            [Required]
            public string Name { get; set; }
            public string UnitCode { get; set; }
            public string Category { get; set; }
        }
 }

