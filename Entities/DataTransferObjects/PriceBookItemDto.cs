
using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddPriceBookItemDto
    {
        public string PriceBookId { get; set; }

        public List<AddItemPriceDto> ItemPrices { get; set; }
        public string ItemId { get; set; }
        public string ItemPackageId { get; set; }
        public string ItemParentId { get; set; }
        public string ItemRecipeId { get; set; }

    }

    public class GetPriceBookItemDto
    {
        public string Id { get; set; }
        public string ItemId { get; set; }
        public string ItemPackageId { get; set; }
        public string ItemParentId { get; set; }
        public string ItemRecipeId { get; set; }
        public List<GetItemPriceDto> ItemPrices { get; set; }
        public DateTime DateCreated { get; set; }
    }

    public class UpdatePriceBookItemDto
    {


    }

}
