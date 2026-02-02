
namespace Entities.NonDbModels
{
    public class DateFilter
    {
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        //public FilterOption? FilterBy { get; set; }
    }

    public class DateTimeFilter
    {
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public DateTime? TimeTo { get; set; }
        public DateTime? TimeFrom { get; set; }
        //public FilterOption? FilterBy { get; set; }
    }

    public class ShiftFilter
    {
        public DateTime? ShiftStart { get; set; }
        public DateTime? ShiftEnd { get; set; }
        //public FilterOption? FilterBy { get; set; }
    }
    
    public class GenShiftFilter
    {
        public string ShiftListId { get; set;  }
        public DateTime? ShiftEnd { get; set; }
        //public FilterOption? FilterBy { get; set; }
    }
}
