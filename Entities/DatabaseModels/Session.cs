        
namespace Entities.DatabaseModels
{     
    public class Session : DbEntity
    {
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
        public string RevenueCenterId { get; set; }
        public RevenueCenter RevenueCenter { get; set; }

        public string UserId { get; set; }
        public BaseUser User { get; set; }

        public string ClosedById { get; set; }
        public BaseUser ClosedBy { get; set; }

        public decimal ActualCash { get; set; }
        public decimal ActualCard { get; set; }
        public decimal ActualTransfer { get; set; }
        public decimal ActualChowDeck { get; set; }
        public decimal ActualThirdParty { get; set; }

        public decimal ExpectedCash { get; set; }
        public decimal ExpectedCard { get; set; }
        public decimal ExpectedTransfer { get; set; }
        public decimal ExpectedChowDeck { get; set; }
        public decimal ExpectedThirdParty { get; set; }

        public decimal CashVariance { get; set; }
        public decimal CardVariance { get; set; }
        public decimal TransferVariance { get; set; }
        public decimal ChowDeckVariance { get; set; }
        public decimal ThirdPartyVariance { get; set; }

        public decimal Change { get; set; }

        public string Status { get; set; }

        public DateTime? DateTimeClosed { get; set; }
    }

    public enum SessionStatus
    {
        Open, Closed, Draft
    }
}