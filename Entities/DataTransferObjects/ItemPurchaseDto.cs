using System;
using Entities.NonDbModels;

namespace Entities.DataTransferObjects
{
    public class AddItemPurchaseDto
    {
        public int Quantity { get; set; }

        public decimal PriceSold { get; set; }
    }

    public class GetItemPurchaseDto
    {
        public string Id { get; set; }

        public int Quantity { get; set; }

        public decimal PriceSold { get; set; }

    }
}

