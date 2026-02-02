using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Repository.ModelRepositories
{
    public class UserRepository : RepositoryBase<BaseUser>, IUserRepository
    {
        public UserRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }

        public async ValueTask<ServiceResponseModel<BaseUser>> Login(LoginRequestModel request, UserType userType, bool trackChanges)
        {

            var user = await ListAll(trackChanges)   
                .FirstOrDefaultAsync(c => c.PhoneNumber == request.IdNumber && c.UserType == userType)
                ??
                await ListAll(trackChanges)
                .FirstOrDefaultAsync(c => c.IdNumber == request.IdNumber && c.UserType == userType);


            if (user is null)
            {
                return new ServiceResponseModel<BaseUser>()
                {
                    Message = $"IdNumber {request.IdNumber} Does not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<BaseUser>()
                {
                    Message = "Successful",
                    Status = ResponseStatus.NoContent
                };
            }

        }

        public async Task<ServiceResponseModel<BaseUser>> CreateUser(BaseUser baseUser, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(baseUser);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<BaseUser>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == baseUser.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<BaseUser>()
                {
                    Message = "Failed to create BaseUser",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveUser(BaseUser user)
        {

            if (!await Delete(user))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete User"
                };
            }
            else
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Success,
                    Message = "success",
                    Data = true
                };
            }
        }

        public async Task<BaseUser> ListAllUsers(string userName,bool trackChanges)
        {
            return await ListAll(trackChanges)
            .FirstOrDefaultAsync(c => c.UserName == userName);
        }

        public async Task<BaseUser> GetUserById(string userId, bool trackChanges)
        {
            return await ListAll(trackChanges)
            .FirstOrDefaultAsync(c => c.Id == userId);
        }
        
    }
}

