using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects.Integrations.Mosaic
{
    public class CreateMemberDto 
    {
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        [Required]
        public string MembershipGroupId { get; set; }
        public string MembershipTierId { get; set; }
        public string OrganizationId { get; set; }
        public string LocationId { get; set; }
    }
    public class SynergyMemberResponseDto
    {
        public string Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsActive { get; set; }
        public MembershipBase MembershipTier { get; set; }
        public MembershipBase MembershipGroup { get; set; }
        public CurrentMembershipPlan CurrentMembershipPlan { get; set; }
    }

    public class CurrentMembershipPlan
    {
        public string CurrentBookingId { get; set; }
        public string CurrentBookingStatus { get; set; }
        public string MemberName { get; set; }
        public string MembershipPlanId { get; set; }
        public string MembershipPlanName { get; set; }
        public string MembershipPlanRate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsExpired { get; set; }
    }

    public class MembershipBase
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
