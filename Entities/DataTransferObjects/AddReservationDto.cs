using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.NonDbModels;

namespace Entities.DataTransferObjects
{
	public class AddReservationDto
	{
		public string TableId {get; set;}

		public int TableNumber {get; set;}
		public int NumberOfGuests {get; set;}

		public string CustomerName {get; set;}
		public string CustomerPhoneNumber {get; set;}
		public DateTime StartDate {get; set;}
		public DateTime EndDate {get; set;}
		public decimal DownPayment { get; set; }
    }

    public class GetReservationDto
	{
		public string Id { get; set; }
		public int TableNumber {get; set;}
		public string TableId { get; set;}
		public string RevenueCenterId {get; set;}
		public string RevenueCenterName {get; set;}
		public int NumberOfGuests {get; set;}
		public string CustomerName {get; set;}
		public string CustomerPhoneNumber {get; set;}
		public DateTime StartDate {get; set;}
		public DateTime EndDate {get; set;}
        public decimal DownPayment { get; set; }
    }

	public class UpdateReservationDto
	{
		public int TableNumber {get; set;}
		public int NumberOfGuests {get; set;}
		public string CustomerName {get; set;}
		public string CustomerPhoneNumber {get; set;}
		public DateTime StartDate {get; set;}
		public DateTime EndDate {get; set;}

	}

}
