using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IVendorRepository
    {
        Task<ServiceResponseModel<List<Vendor>>> GetAllVendor(bool trackChanges);
        Task<ServiceResponseModel<List<Vendor>>> GetAllVendorsByRestaurant(string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<Vendor>> GetRequestVendor(string restaurantId, string itemId, bool trackChanges);

        Task<ServiceResponseModel<Vendor>> AddVendor(Vendor vendor, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveVendor(Vendor vendor);

        Task<ServiceResponseModel<Vendor>> GetVendor(string vendorId, bool trackChanges);

        Task<ServiceResponseModel<Vendor>> UpdateVendor(Vendor newVendor, bool trackChanges);
    }
}
