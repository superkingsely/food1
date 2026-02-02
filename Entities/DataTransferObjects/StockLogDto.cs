using System.Collections.Generic;
using System;
using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
  public class GetStockLogDto
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        //public GetSimplifiedUserDto User { get; set; }
        public string Activity { get; set; }
        public DateTime DateCreated { get; set; }
    }


    public class GetDeductionLogDto
    {
        //public string Id { get; set; }
        //public string ItemId { get; set; }
        public string Item { get; set; }
        public string Reason { get; set; }
        public string UnitOfMeasurement { get; set; }
        public string StoreLocation { get; set; }
        public string OriginLocation { get; set; }
        public double QuantityDeducted { get; set;}
        public double QuantityAdded { get; set;}
        public double OpeningQuantity { get; set;}
        public double ClosingQuantity { get; set;}
        public string Activity { get; set; }
        public DateTime DateCreated { get; set; }
    }

    
}
