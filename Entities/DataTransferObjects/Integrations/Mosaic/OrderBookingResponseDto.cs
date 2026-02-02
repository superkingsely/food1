using Entities.DataTransferObjects.Integrations.Mosaic;

namespace Entities.DataTransferObjects.Integrations.Mosaic
{
    public class FoodeaseOrderBookingResponseDto
    {
        public string Id { get; set; }
        public SynergyMemberResponseDto Member { get; set; }
        public int FoodEaseGuestCount { get; set; }
        public string PricingRate { get; set; }
        public string BookingStatus { get; set; }
        public string BookingType { get; set; }
        public decimal Amount { get; set; }
        public string FoodEaseSalesChannel { get; set; }
        public string FoodEaseSource { get; set; }
        public List<SynergyPaymentChannelResponseDto> FoodEasePaymenstChannels { get; set; }
        public List<SynergyOrderItemsResponseDto> FoodEaseOrderItems { get; set; }
    }

    public class SynergyPaymentChannelResponseDto
    {
        public decimal AmountPaid { get; set; }
        public string Channel { get; set; }
    }

    public class SynergyOrderItemsResponseDto
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string SalesChannel { get; set; }
        public int OriginalQuantity { get; set; }
        public decimal SellingPrice { get; set; }
    }
}
