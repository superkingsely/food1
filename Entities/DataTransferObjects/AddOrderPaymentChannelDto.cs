using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.DatabaseModels;
using Entities.NonDbModels;

namespace Entities.DataTransferObjects
{
    public class AddOrderPaymentChannelDto
    {
        public decimal AmountPaid { get; set; }

        // public string RestaurantId { get; set; }

        // public string OrderId {get; set;}

        public string Channel { get; set; }
    }

    public class GetOrderPaymentChannelDto
    {
        public string Id { get; set; }
        public string OrderId {get; set;}

        public decimal AmountPaid { get; set; }

        public string RestaurantId { get; set; }
       
        public string Channel { get; set; }
    }

    public class GetPaymentChannelDto
    {
        public string Id { get; set; }

        public decimal AmountPaid { get; set; }

        public string RestaurantId { get; set; }
       
        public string Channel { get; set; }

        public string OrderId { get; set; }
        
        public string OrderPaymentChannelId { get; set; }
        
    }

    public class GetReportChannelsDto
    {
        public string Id { get; set; }
        public string OrderId {get; set;}

        public decimal AmountPaid { get; set; }

        public string RestaurantId { get; set; }
       
        public string Channel { get; set; }
    }

}

