using Entities.NonDbModels;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class UnitOfMeasurementRelationship : DbEntity
    {
        public string UnitOfMeasurementId { get; set; }
        public UnitOfMeasurement UnitOfMeasurement { get; set; }
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        public string BaseUnit { get; set; }
        //public UnitOfMeasurement BaseUnit { get; set; }

        public string UnitTwoId { get; set; }
        public UnitOfMeasurement UnitTwo { get; set; }

        public double Ratio { get; set; }
        //public double Value { get; set; }
    }
}
