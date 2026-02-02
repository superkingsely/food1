namespace Entities.DataTransferObjects.Integrations.Mosaic
{
    public class SynergyMembershipTierRequest : SynergyRequestBase
    {
        public string OrganizationId { get; set; }
        public string MembershipGroupId { get; set; }
    }
    public class SynergyMembershipTierResponse : MembershipBase
    {
        public string OrganizationId { get; set; }
        public string MembershipGroupId { get; set; }
        public string MembershipGroup { get; set; }
        public string Organization { get; set; }
    }

    public class SynergyRequestBase
    {
        public int? Page { get; set; }
        public int? PerPage { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
    }
}
