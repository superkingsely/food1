using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
	public interface ILoyaltyRevRepository 
	{
        IQueryable<LoyaltyRev> ListLoyalty(bool trackChanges);
        Task<ServiceResponseModel<bool>> RemoveLoyaltyRevs(List<LoyaltyRev> sources);
        
	}
}