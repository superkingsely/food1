

using Entities.DatabaseModels;

namespace Entities.DataTransferObjects
{
    public class AddItemLogDto
    {
       public string Activity { get; set; }
        public string RestaurantId { get; set; }
        public string ItemId { get; set; }
        public string StaffId { get; set; }
    }

    public class GetItemLogDto
    {
        public string Activity { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string ItemId { get; set; }
        public string Item { get; set; }
        public string StaffId { get; set; }
        public string Staff { get; set; }
        public DateTime DateCreated { get; set; }
    }

}