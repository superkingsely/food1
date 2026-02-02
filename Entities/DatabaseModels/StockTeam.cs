using System;
using System.Collections.Generic;


namespace Entities.DatabaseModels
{
    public class StockTeams : DbEntity
    {
        public Restaurant Restaurant { get; set; }
        public string RestaurantId { get; set; }
        public List<string> EmailRecipients { get; set; }
        public string TeamName { get; set; }
    }
}
