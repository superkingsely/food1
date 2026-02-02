using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
	public interface IUserRepository
	{
        ValueTask<ServiceResponseModel<BaseUser>> Login(LoginRequestModel request, UserType userType, bool trackChanges);
        Task<BaseUser> GetUserById(string userId, bool trackChanges);
        Task<BaseUser> ListAllUsers(string userName,bool trackChanges);
    }
}

