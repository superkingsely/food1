
using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddPriceBookDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string RestaurantId { get; set; }
        public List<AddPriceBookItemDto> Items { get; set; }

    }

    public class GetPriceBookDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string RestaurantId { get; set; }
        public List<GetPriceBookItemDto> PriceBookItems { get; set; }
        public DateTime DateCreated { get; set; }
    }

    public class UpdatePriceBookDto
    {
       
       
    }

}
