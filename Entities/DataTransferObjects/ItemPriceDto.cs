
using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddItemPriceDto
    {
        public string PriceBookItemId { get; set; }

        public decimal Price { get; set; }

        public string RevenueCenterId { get; set; }

    }

    public class GetItemPriceDto
    {
        public string Id { get; set; }

        public string PriceBookItemId { get; set; }

        public decimal Price { get; set; }

        public string RevenueCenterId { get; set; }
    }

    public class UpdateItemPriceDto
    {


    }

}
