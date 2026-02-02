using System;
using System.ComponentModel.DataAnnotations;
using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddShiftListDto
    {
        public string RestaurantId {get; set;}
        public string Name { get; set; }
        public List<AddShiftItemDto> Items { get; set; }

    }

    public class AddShiftItemDto
    {
        public string ItemId { get; set; }

    }
    public class GetShiftItemDto
    {
        public string ItemId { get; set; }
        public string Item { get; set; }

    }

    public class GetShiftListDto
    {
        public string Id { get; set; }
        public string RestaurantId {get; set;}
        public string Restaurant { get; set; }
        public string Name { get; set; }
        public List<GetShiftItemDto> Items { get; set; }
        public DateTime DateCreated {get; set;}
        public bool IsActive { get; set; }
    }

    public class UpdateShiftListDto
    {
        public string Name { get; set; }
        public List<AddShiftItemDto> Items { get; set; }
    }
    
}

