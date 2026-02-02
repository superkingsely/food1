namespace Entities.DataTransferObjects.Integrations.Mosaic
{
    public class SynergyMembershipGroupRequest : SynergyRequestBase
    {
        public string OrganizationId { get; set; }
    }
    public class SynergyMembershipGroupResponse : MembershipBase
    {
        public string OrganizationId { get; set; }
        public string Organization { get; set; }
    }
}
