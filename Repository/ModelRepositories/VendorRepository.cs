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
    internal class VendorRepository : RepositoryBase<Vendor>, IVendorRepository
    {
        public VendorRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<Vendor>> AddVendor(Vendor vendor, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(vendor);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Vendor>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == vendor.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Vendor>()
                {
                    Message = "Failed to create Vendor",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<Vendor>>> GetAllVendor(bool trackChanges)
        {
            var vendor = await ListAll(trackChanges)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (vendor.Count <= 0)
            {
                return new ServiceResponseModel<List<Vendor>>()
                {
                    Message = "No content",
                    Data = new List<Vendor>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<Vendor>>()
                {
                    Status = ResponseStatus.Success,
                    Data = vendor,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<Vendor>>> GetAllVendorsByRestaurant(string restaurantId, bool trackChanges)
        {
            var centers = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.VendorItems)
                .ThenInclude(ci => ci.Item)
                .Where(c => c.RestaurantId == restaurantId )
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (centers.Count <= 0)
            {
                return new ServiceResponseModel<List<Vendor>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Vendor>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Vendor>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = centers
                };
            }
        }

        public async Task<ServiceResponseModel<Vendor>> GetRequestVendor(string restaurantId, string itemId, bool trackChanges)
        {
            var centers = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.VendorItems)
                .ThenInclude(ci => ci.Item)
                .Where(c => c.RestaurantId == restaurantId)
                .FirstOrDefaultAsync(c => c.VendorItems.Any(ci => ci.ItemId == itemId));

            if (centers is null)
            {
                return new ServiceResponseModel<Vendor>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = null
                };
            }
            else
            {
                return new ServiceResponseModel<Vendor>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = centers
                };
            }
        }

        public async Task<ServiceResponseModel<Vendor>> GetVendor(string vendorId, bool trackChanges)
        {
            var vendor = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.VendorItems)
                .ThenInclude(ci => ci.Item)
                .FirstOrDefaultAsync(c => c.Id == vendorId);

            if (vendor is null)
            {
                return new ServiceResponseModel<Vendor>()
                {
                    Message = "Vendor not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Vendor>()
                {
                    Data = vendor,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveVendor(Vendor vendor)
        {
            if (!await Delete(vendor))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete vendor"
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

        public async Task<ServiceResponseModel<Vendor>> UpdateVendor(Vendor newVendor, bool trackChanges)
        {
            await Update(newVendor);
            return await GetVendor(newVendor.Id, trackChanges);
        }
    }
}
