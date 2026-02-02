namespace Entities.DataTransferObjects
{

    public class AddSessionDto
    {
        public string UserId { get; set; }
        public string RestaurantId { get; set; }
        public string RevenueCenterId { get; set; }
    }

    public class CloseSessionDto
    {
        public string RestaurantId { get; set; }
        public string SessionId { get; set; }
        public decimal ActualCash { get; set; }
        public decimal ActualCard { get; set; }
        public decimal ActualTransfer { get; set; }
        public decimal ActualChowDeck { get; set; }
        public decimal ActualThirdParty{ get; set; }

    }

    public class GetSessionDto
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string StaffName { get; set;}
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string RevenueCenterId { get; set; }
        public string RevenueCenter { get; set; }
        public string ClosedById { get; set; }
        public string ClosedBy { get; set; }
        public decimal ActualCash { get; set; }
        public decimal ActualCard { get; set; }
        public decimal ActualTransfer { get; set; }
        public decimal ActualChowDeck { get; set; }
        public decimal ActualThirdParty { get; set; }

        public decimal ExpectedCash { get; set; }
        public decimal ExpectedCard { get; set; }
        public decimal ExpectedTransfer { get; set; }
        public decimal ExpectedChowDeck { get; set;}
        public decimal ExpectedThirdParty { get; set; }


        public decimal CashVariance { get; set; }
        public decimal CardVariance { get; set; }
        public decimal TransferVariance { get; set; }
        public decimal ChowDeckVariance { get; set; }
        public decimal ThirdPartyVariance { get; set; }


        public decimal Change { get; set; }

        public string Status { get; set; }
        public DateTime? DateTimeClosed { get; set; }

        public DateTime? DateModified { get; set; }
        public DateTime DateCreated { get; set; }
    }


}