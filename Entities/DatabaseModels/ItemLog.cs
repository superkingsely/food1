using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Policy;

namespace Entities.DatabaseModels
{
    public class ItemLog : DbEntity
    {

        [Required]
        public string Activity { get; set; }
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        public string ItemId { get; set; }
        public Item Item { get; set; }
        public string StaffId { get; set; }
        public Staff Staff { get; set; }
        public ItemLog()
        {

        }
    }
}