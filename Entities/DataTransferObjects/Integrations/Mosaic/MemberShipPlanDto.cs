namespace Entities.DataTransferObjects.Integrations.Mosaic
{
    public class SynergyMembershipPlanRequest : SynergyRequestBase
    {
        public string OrganizationId { get; set; }
        public string MembershipGroupId { get; set; }
        public string MembershipTierId { get; set; }
        public string SpaceId { get; set; }
        public string LocationId { get; set; }
        public string SearchByName { get; set; }
        public int? MinimumAmount { get; set; }
        public int? MaximumAmount { get; set; }
    }
    public class SynergyMembershipPlanResponse : MembershipBase
    {
        public string OrganizationId { get; set; }
        public string MembershipGroupId { get; set; }
        public string PricingRate { get; set; }
        public string BookingType { get; set; }
        public int DurationInDays { get; set; }
        public string MembershipGroup { get; set; }
        public string MembershipTierId { get; set; }
        public string MembershipTier { get; set; }
        public string Location { get; set; }
        public string Organization { get; set; }
    }
}
