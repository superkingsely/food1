using System;
namespace Entities.DatabaseModels
{
    public class UnitOfMeasurement : DbEntity
    {
        public string Name { get; set; }
     
        public string UnitCode { get; set; }

        public string Category { get; set; }

        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set;}
    }

    public enum UnitOfMeasureCategory
    {
        Weight, Unit, Length, Distance, Volume
    }
}

