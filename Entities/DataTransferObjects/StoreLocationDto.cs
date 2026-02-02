using System;
using Entities.NonDbModels;

namespace Entities.DataTransferObjects
{
        public class AddStoreLocationDto
	{       
                public string Name { get; set; }
                public string Description { get; set; }
                // public string PhoneNumber { get; set; }
                // public string Email { get; set; }
                public string Location { get; set; }
                public string Address { get; set; }
                public string RestaurantId { get; set; }
                public string RevenueCenterId { get; set; }
                public bool IsPrimary { get; set; }
                public bool IsWarehouse { get; set; }
        }

    public class AddItemLocationDto
    {
        public string StoreLocationId { get; set; }
        //public string ItemId { get; set; }
        public bool IsPrimary { get; set; }

    }

    public class GetItemLocationDto
    {
        public string StoreLocation { get; set; }
        public string StoreLocationId { get; set; }
        public string Item { get; set; }
        public string ItemId { get; set; }
        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }

    }

    public class GetStoreLocationDto
	{       
                public string Id { get; set; }
                public string Name { get; set; }
                public string Description { get; set; }
                // public string PhoneNumber { get; set; }
                // public string Email { get; set; }
                public string Location { get; set; }
                public string Address { get; set; }
                public string RevenueCenterId { get; set; }
                public string RevenueCenter { get; set; }
                
                public GetRestaurantDto Restaurant {get; set;}
                public bool IsActive{ get; set; }
                public bool IsPrimary{ get; set; }
                public bool IsWarehouse { get; set; }

        }

        public class UpdateStoreLocationDto
	{       
                public string Name { get; set; }
                public string Description { get; set; }
                // public string PhoneNumber { get; set; }
                // public string Email { get; set; }
                public string Location { get; set; }
                public string Address { get; set; }
                public string RevenueCenterId { get; set; }
                public bool IsPrimary { get; set; }
                public bool IsWarehouse { get; set; }
              
        }
}