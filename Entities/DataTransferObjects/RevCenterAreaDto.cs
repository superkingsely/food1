
using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddRevCenterAreaDto
    {
        public string ItemPreparationAreaId { get; set; }
        //public string ItemId { get; set; }

    }

    public class GetRevCenterAreaDto
    {
        public string Id { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public string ItemPreparationArea { get; set; }
        public string Item { get; set; }
        public string ItemId { get; set; }
        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }
        public string PrinterIp { get; set; }
    }
    
    public class GetRecipeAreaDto
    {
        public string Id { get; set; }
        public string ItemPreparationAreaId { get; set; }
        public string ItemPreparationArea { get; set; }
        public string ItemRecipe { get; set; }
        public string ItemRecipeId { get; set; }
        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }
    }

    public class UpdateRevCenterAreaDto
    {


    }

}
