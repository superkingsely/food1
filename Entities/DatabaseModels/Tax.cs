using System;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class Tax : DbEntity
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public Restaurant Restaurant {get; set;}
        public string RestaurantId {get; set;}
        public List<TaxRevenueCenter> RevenueCenters { get; set; }

    }

    public class OrderTax : DbEntity
    {
        public Tax Tax {get; set;}
        public string TaxId {get; set;}

        public Order Order {get; set;}
        public string OrderId {get; set;} 
        public decimal Amount { get; set; }
        public decimal Rate { get; set; }
    }
}


