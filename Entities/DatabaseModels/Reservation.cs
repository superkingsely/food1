using System;
namespace Entities.DatabaseModels
{
	public class Reservation : DbEntity
	{
		public Table Table {get; set;}
		public string TableId {get; set;}

		public int TableNumber {get; set;}
		public int NumberOfGuests {get; set;}

		public string CustomerName {get; set;}
		public string CustomerPhoneNumber {get; set;}
		public DateTime StartDate {get; set;}
		public DateTime EndDate {get; set;}
        public decimal DownPayment { get; set; }
    }
}

