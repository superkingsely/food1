namespace Entities.DataTransferObjects.Integrations.Synergy
{
    public class FoodeaseOrderBookingRequestDto
    {
        // public string OrderId { get; set; }
        // public string PhoneNumber { get; set; }
        public string MemberId { get; set; }
        public int GuestCount { get; set; }
        public string StaffName { get; set; }
        public decimal Amount { get; set; }
        public string SalesChannel { get; set; }
        public string Source { get; set; }
        public List<SynergyPaymentChannelRequestDto> PaymentChannels { get; set; }
        public List<SynergyOrderItemsRequestDto> OrderItems { get; set; }
    }

    public class SynergyPaymentChannelRequestDto
    {
        public decimal AmountPaid { get; set; }
        public string Channel { get; set; }
    }

    public class SynergyOrderItemsRequestDto
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public decimal Price { get; set; }
        public double Quantity { get; set; }
        public string SalesChannel { get; set; }
        public double OriginalQuantity { get; set; }
        public decimal SellingPrice { get; set; }
    }
}
