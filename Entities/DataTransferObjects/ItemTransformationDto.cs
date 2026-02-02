using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace Entities.DataTransferObjects
{
    public class CreateItemTransformationDto
    {
        //public string ItemStoreId { get; set; }
        public string ItemId { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public double CostPer { get; set; }
        public double Quantity { get; set; }
        public double Waste { get; }
    }


    public class GetItemTransformationDto
    {
        public string Id { get; set; }
        //public string ItemStoreId { get; set; }
        public string ItemId { get; set; }
        public string Item { get; set; }
        public string StoreLocationId { get; set; }
        public string StoreLocation { get; set; }

        public string UnitOfMeasurementId { get; set; }
        public string UnitOfMeasurement { get; set; }

        public double CostPer { get; set; }

        public double Quantity { get; set; }
        public double Waste { get; }


    }

    public class UpdateItemTransformationDto
    {
        //public string ItemStoreId { get; set; }
        public string ItemId { get; set; }
        public string UnitOfMeasurementId { get; set; }
        public double CostPer { get; set; }
        public double Quantity { get; set; }
        public double Waste { get; }
       
    }
}
