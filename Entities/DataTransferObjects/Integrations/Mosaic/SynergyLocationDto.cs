namespace Entities.DataTransferObjects.Integrations.Mosaic
{
    public class SynergyLocationRequest : SynergyRequestBase
    {
        public string SearchByName { get; set; }
        public string SearchByState { get; set; }
        public string OrganizationId { get; set; }
    }

    public class SynergyLocationResponse : MembershipBase
    {
        public string Address { get; set; }
        public SynergyLocationState State { get; set; }
        public string ContactNumber { get; set; }
        public string ContactEmail { get; set; }
        public string OrganizationName { get; set; }
    }
    public class SynergyLocationState
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string StateCode { get; set; }
    }
}
