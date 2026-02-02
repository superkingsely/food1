using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.Mosaic;
using Entities.DataTransferObjects.Integrations.Synergy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IMosaicService
    {
       Task<ServiceResponseModel<SynergyMemberResponseDto>> GetMemberByPhone(string phoneNumber, string organizationId, CancellationToken token);
       Task<ServiceResponseModel<FoodeaseOrderBookingResponseDto>> AssignOrderToBooking(FoodeaseOrderBookingRequestDto model, CancellationToken token);
       Task<ServiceResponseModel<SynergyMemberResponseDto>> CreateMember(CreateMemberDto model, CancellationToken token);
       Task<ServiceResponseModel<List<SynergyMembershipTierResponse>>> GetMemberbershipTiers(SynergyMembershipTierRequest model,  CancellationToken token);
       Task<ServiceResponseModel<List<SynergyMembershipGroupResponse>>> GetMemberbershipGroups(SynergyMembershipGroupRequest model,  CancellationToken token);
       Task<ServiceResponseModel<List<SynergyMembershipPlanResponse>>> GetMemberbershipPlans(SynergyMembershipPlanRequest model,  CancellationToken token);
       Task<ServiceResponseModel<List<MembershipBase>>> GetOrganizations(SynergyOrganizationRequest model,  CancellationToken token);
       Task<ServiceResponseModel<List<SynergyLocationResponse>>> GetLocations(SynergyLocationRequest model,  CancellationToken token);
    }
}

