using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IVendorService
    {
        Task<ServiceResponseModel<List<GetVendorDto>>> GetAllVendor();
        Task<ServiceResponseModel<List<GetVendorDto>>> GetAllVendorsByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<GetVendorDto>> GetRequestVendor(string restaurantId, string itemId, bool trackChanges);

        Task<ServiceResponseModel<GetVendorDto>> GetVendor(string vendorId, bool trackChanges);

        Task<ServiceResponseModel<GetVendorDto>> AddVendor(AddVendorDto vendorDto, bool trackChanges);

        Task<ServiceResponseModel<GetVendorDto>> UpdateVendor(string vendorId, UpdateVendorDto model);

        Task<ServiceResponseModel<GetVendorDto>> ToggleVendor(string vendorId);
    }
}
