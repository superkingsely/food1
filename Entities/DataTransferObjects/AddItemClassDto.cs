using System;
using Entities.NonDbModels;

namespace Entities.DataTransferObjects
{
	public class AddItemClassDto
	{
		public string Name { get; set; }
		public string RestaurantId { get; set; }
        public string ItemCategory { get; set; }
        public string StockTeam { get; set;}
        //public string RevenueCenterId { get; set; }
        public List<AddClassRevenueCenterDto> RevenueCenters { get; set; }
        public List<AddItemSourceDto> Sources { get; set; }
	}

    public class UpdateItemClassDto
    {
        public string Name { get; set; }
        public bool POSEnabled { get; set; }
        public string ItemCategory { get; set; }
        public string StockTeam { get; set;}
        //public string RestaurantId { get; set; }
       public List<AddClassRevenueCenterDto> RevenueCenters { get; set; }
       public List<AddItemSourceDto> Sources { get; set; }
    }

    public class GetItemClassDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string RestaurantId { get; set; }
        public string ItemCategory { get; set; }
        public bool POSEnabled { get; set; }
        public string StockTeam { get; set;}
        public List<GetClassRevenueCenterDto> RevenueCenters { get; set; }
        public List<GetItemClassSourceDto> Sources { get; set; }
        public bool IsActive {get; set;}
        
    }
}

