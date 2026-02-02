using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.NonDbModels;

namespace Entities.DataTransferObjects
{
	public class AddTableDto
	{
		//public string Name { get; set; }
		public int TableNumber { get; set; }
		public string RevenueCenterId { get; set; }
		//public string TableStatus { get; set; }
        public int NumberOfGuests { get; set; }
    }

    public class UpdateTableDto
    {
        public string Name { get; set; }
        //public TableStatus TableStatus { get; set; }
        public int NumberOfGuests { get; set; }
    }

    public class GetTableDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int TableNumber { get; set; }
        public string RevenueCenterId { get; set; }
        public string TableStatus { get; set; }
        public int NumberOfGuests { get; set; }
        public bool IsActive {get; set;}
    }

    public class AddMultipleTableDto
    {
       // public string Name { get; set; }
		//public int TableNumber { get; set; }
		public string RevenueCenterId { get; set; }
        public int NumberOfGuests { get; set; }

        public int NumberOfTables { get; set; }
    }
}

