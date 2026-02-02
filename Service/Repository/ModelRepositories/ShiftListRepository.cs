using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    internal class ShiftListRepository : RepositoryBase<ShiftList>, IShiftListRepository
    {
        public ShiftListRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<ShiftList>> AddShiftList(ShiftList shiftList, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(shiftList);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<ShiftList>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == shiftList.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<ShiftList>()
                {
                    Message = "Failed to create ShiftList",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<ShiftList>>> GetAllShiftList(string restaurantId, bool showInActive, bool trackChanges)
        {
            var ShiftList = await ListAll(trackChanges)
                .Where(c => c.IsActive == true || c.IsActive == showInActive)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (ShiftList.Count <= 0)
            {
                return new ServiceResponseModel<List<ShiftList>>()
                {
                    Message = "No content",
                    Data = new List<ShiftList>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ShiftList>>()
                {
                    Status = ResponseStatus.Success,
                    Data = ShiftList,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<ShiftList>>> GetAllActive(string restaurantId, bool trackChanges)
        {
            var ShiftList = await ListAll(trackChanges)
                .Where(c => c.IsActive)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.Restaurant)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (ShiftList.Count <= 0)
            {
                return new ServiceResponseModel<List<ShiftList>>()
                {
                    Message = "No content",
                    Data = new List<ShiftList>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<ShiftList>>()
                {
                    Status = ResponseStatus.Success,
                    Data = ShiftList,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<ShiftList>> GetShiftList(string shiftListId, bool trackChanges)
        {
            var shiftList = await ListAll(trackChanges)
            .Include(c => c.Restaurant)
            .Include(c => c.Items)
            .ThenInclude(c => c.Item)
            .OrderByDescending(c => c.DateCreated)
            .FirstOrDefaultAsync(c => c.Id == shiftListId); 

            if (shiftList is null)
            {
                return new ServiceResponseModel<ShiftList>()
                {
                    Message = "ShiftList not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<ShiftList>()
                {
                    Data = shiftList,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveShiftList(ShiftList shiftList)
        {
            if (!await Delete(shiftList))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete ShiftList"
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

        public async Task<ServiceResponseModel<ShiftList>> UpdateShiftList(ShiftList newShiftList, bool trackChanges)
        {
            await Update(newShiftList);
            return await GetShiftList(newShiftList.Id, trackChanges);
        }
    }
}
