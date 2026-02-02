using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace Entities.DataTransferObjects
{
    public class CreateTransformationDto
    {
        public string RestaurantId { get; set; }
        public string RevenueCenterId { get; set; }
        public string StoreLocationId { get; set; }
        public string RecipeId { get; set;}
        public double Cost { get; set; }
        public string UserId { get; set; }
        public double QuantityTransformed { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public double WasteQuantity { get; set; }
        public List<CreateItemTransformationDto> Items { get; set; }
    }

    public class GetTransformationDto
    {
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string RevCenter { get; set; }
        public string UserId { get; set; }
        public string ReceivedBy { get; set; }
        public string ApprovedBy { get; set; }
        public string StoreLocationId { get; set; }
        public string StoreLocation { get; set; }
        public string RecipeId { get; set;}
        public string Recipe { get; set;}
        public double Cost { get; set; }
        public string Status { get; set; }
        public double QuantityTransformed { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public string UnitOfMeasurement { get; set; }
        public double WasteQuantity { get; set; } 
        public DateTime DateCreated { get; set; }

        public List<GetItemTransformationDto> Items { get; set; }

    }
    public class UpdateTransformationDto
    {
        public double Cost { get; set; }
        public List<UpdateItemTransformationDto> Items { get; set; }
    }

}
