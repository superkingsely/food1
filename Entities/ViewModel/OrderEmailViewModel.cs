using System;
using System.Collections.Generic;
using Entities.DataTransferObjects;

namespace Entities.ViewModel
{
    public class OrderEmailViewModel
    {
        public string Name { get; set; }
        public string OrderSlug { get; set;}
        public decimal TotalAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal Taxes { get; set; }
        public string BarcodeImage { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Id { get; set; }
        public string RestaurantName { get; set; }
        public string RestaurantEmail { get; set; }
        public string RestaurantPhoneNumber { get; set; }
        public string RestaurantAddress { get; set; }
        public DateTime DateOrdered { get; set; }
        public List<OrderItemViewModel> Items { get; set; }
    }

    public class WhatsappEmailViewModel
    {
        public string Name { get; set; }
        public string OrderSlug { get; set;}
        public decimal TotalAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal Taxes { get; set; }
        public string BarcodeImage { get; set; }
        public string PhoneNumber { get; set; }
        public string Notes { get; set; }
        public string Email { get; set; }
        public string Id { get; set; }
        public string RestaurantName { get; set; }
        public string RevenueCenter { get; set; }
        public string RevenueCenterAddress { get; set; }
        public string DeliveryAddress { get; set; }
        public string ServiceType { get; set; }
        public DateTime DateOrdered { get; set; }
        public List<OrderItemViewModel> Items { get; set; }
    }

    public class OrderItemViewModel
    {
        public int Quantity { get; set; }
        public string Item { get; set; }
        public decimal Amount { get; set; }
    }

    // public class OrderTaxViewModel
    // {

    // }
}
