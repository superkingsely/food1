using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Policy;

namespace Entities.DatabaseModels
{
    public class DeviceToken : DbEntity
    {
        public string Token { get; set; } 
        public RevenueCenter RevenueCenter { get; set; }
        public string RevenueCenterId { get; set; }
        
    }
}