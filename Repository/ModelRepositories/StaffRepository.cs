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
    internal class StaffRepository : RepositoryBase<Staff>, IStaffRepository
    {
        public StaffRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<Staff>> AddStaff(Staff staff, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(staff);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Staff>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == staff.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Staff>()
                {
                    Message = "Failed to create staff",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<Staff>> AddMultiStaff(List<Staff> staff, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(staff);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Staff>()
                {
                    // Data = await ListAll(trackChanges)
                    // .FirstOrDefaultAsync(c => c.Id == staff.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Staff>()
                {
                    Message = "Failed to create staff",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<Staff>>> GetAllStaff(bool trackChanges)
        {
            var staff = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                .Include(c => c.ItemPreparationArea)
                .Include(c => c.User)
                .Include(c => c.Role)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(staff.Count <= 0)
            {
                return new ServiceResponseModel<List<Staff>>()
                {
                    Message = "No content",
                    Data = new List<Staff>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<Staff>>()
                {
                    Status = ResponseStatus.Success,
                    Data = staff,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<Staff>>> GetAllStaffByRestaurant(string restaurantId, bool trackChanges)
        {
            var centers = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                .Include(c => c.ItemPreparationArea)
                .Where(c => c.RestaurantId == restaurantId )
                .Include(c => c.User)
                .Include(c => c.Role)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (centers.Count <= 0)
            {
                return new ServiceResponseModel<List<Staff>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Staff>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Staff>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = centers
                };
            }
        }

        public async Task<ServiceResponseModel<List<Staff>>> FetchDrivers(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var centers = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                .Include(c => c.ItemPreparationArea)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => string.IsNullOrEmpty(c.RevenueCenterId) || c.RevenueCenterId == revenueCenterId)
                .Where(c => c.Driver == true)
                .Where(c => c.IsActive == true)
                .Include(c => c.User)
                .Include(c => c.Role)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (centers.Count <= 0)
            {
                return new ServiceResponseModel<List<Staff>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Staff>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Staff>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = centers
                };
            }
        }

        public async Task<ServiceResponseModel<Staff>> GetStaff(string staffId, bool trackChanges)
        {
            //var staff = await FindByCondition(c => c.Id == staffId, trackChanges);
            var staff = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                .Include(c => c.ItemPreparationArea)
                .Include(c => c.User)
                .Include(c => c.Role)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == staffId);


            if (staff is null)
            {
                return new ServiceResponseModel<Staff>()
                {
                    Message = "staff not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Staff>()
                {
                    Data = staff,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<Staff>> GetStaffByIDNumber(string idNumber, bool trackChanges)
        {
            var staff = await FindByCondition(c => c.IdNumber == idNumber, trackChanges);

            if(staff is null)
            {
                return new ServiceResponseModel<Staff>()
                {
                    Message = "staff not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Staff>()
                {
                    Data = staff,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<Staff>> GetStaffByDets(string idNumber, string pin, bool trackChanges)
        {
            var staff = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenter)
                .Include(c => c.ItemPreparationArea)
                .Include(c => c.User)
                .Include(c => c.Role)
                .OrderByDescending(c => c.DateCreated)
                //.Where(c => c.HashedPin == pin)
                .FirstOrDefaultAsync(c => c.IdNumber == idNumber);
               

            if(staff is null)
            {
                return new ServiceResponseModel<Staff>()
                {
                    Message = "staff not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Staff>()
                {
                    Data = staff,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public IQueryable<Staff> ListAllStaff (bool trackChanges)
        {
            return ListAll(trackChanges);
               
        }

        public async Task<ServiceResponseModel<bool>> RemoveStaff(Staff staff)
        {
            if(!await Delete(staff))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete staff"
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

        public async Task<ServiceResponseModel<Staff>> UpdateStaff(Staff newStaff, bool trackChanges)
        {
            await Update(newStaff);
            return await GetStaff(newStaff.Id, trackChanges);
        }
    }
}
