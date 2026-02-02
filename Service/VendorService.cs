using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Service.Contracts;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Service
{
    public class VendorService : IVendorService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public VendorService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetVendorDto>> AddVendor(AddVendorDto vendorDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(vendorDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetVendorDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var vendorToAdd = new Vendor()
            {
                Name = vendorDto.Name.Trim(),
                RestaurantId = vendorDto.RestaurantId,
                PhoneNumber = vendorDto.PhoneNumber,
                Email = vendorDto.Email,
                Website = vendorDto.Website,
                Currency = Currency.NGN.ToString(),
                Address = vendorDto.Address,
                City = vendorDto.City,
                State = vendorDto.State,
                Purpose = vendorDto.Purpose,
                AccountNumber = vendorDto.AccountNumber,
                Bank = vendorDto.Bank,
                SecondaryContact = vendorDto.SecondaryContact,
                SocialMediaHandle = vendorDto.SocialMediaHandle,
                NafdacRegistrationNumber = vendorDto.NafdacRegistrationNumber,
                NafdacRegistrationProof = vendorDto.NafdacRegistrationProof,
                CACRegistrationNumber = vendorDto.CACRegistrationNumber,
                CACRegistrationProof = vendorDto.CACRegistrationProof,
                MenuList = vendorDto.MenuList,
                TaxIdentificationNumber = vendorDto.TaxIdentificationNumber,
                ProductCategory = vendorDto.ProductCategory,
                DeliveryLocations = vendorDto.DeliveryLocations

        };

        var vendorItems = new List<VendorItems>();
        if (vendorDto.VendorItems != null && vendorDto.VendorItems.Count > 0)
        {
            foreach (var item in vendorDto.VendorItems)
            {
                vendorItems.Add(new VendorItems
                {
                    ItemId = item.ItemId,
                    VendorId = vendorToAdd.Id
                });
            }
        }

         vendorToAdd.VendorItems = vendorItems;

            var createResult = await _repositoryManager.Vendor
                .AddVendor(vendorToAdd, trackChanges);

            return new ServiceResponseModel<GetVendorDto>()
            {
                Data = mapper.Map<GetVendorDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetVendorDto>>> GetAllVendor()
        {
            var vendor = await _repositoryManager.Vendor
                .GetAllVendor(false);

            return new ServiceResponseModel<List<GetVendorDto>>()
            {
                Data = mapper.Map<List<GetVendorDto>>(vendor.Data),
                Message = vendor.Message,
                Status = vendor.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetVendorDto>>> GetAllVendorsByRestaurant(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetVendorDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var vendors = await _repositoryManager.Vendor.GetAllVendorsByRestaurant(restaurantId, false);

            return new ServiceResponseModel<List<GetVendorDto>>()
            {
                Data = mapper.Map<List<GetVendorDto>>(vendors.Data),
                Message = vendors.Message,
                Status = vendors.Status
            };
        }

        public async Task<ServiceResponseModel<GetVendorDto>> GetVendor(string vendorId, bool trackChanges)
        {
            var result = await _repositoryManager.Vendor.GetVendor(vendorId, trackChanges);

            return new ServiceResponseModel<GetVendorDto>()
            {
                Data = mapper.Map<GetVendorDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetVendorDto>> GetRequestVendor(string restaurantId, string itemId, bool trackChanges)
        {
            var result = await _repositoryManager.Vendor.GetRequestVendor(restaurantId, itemId, trackChanges);

            return new ServiceResponseModel<GetVendorDto>()
            {
                Data = mapper.Map<GetVendorDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetVendorDto>> ToggleVendor(string vendorId)
        {
            var checkForVendor = await _repositoryManager.Vendor.GetVendor(vendorId, true);

            if (checkForVendor.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetVendorDto>()
                {
                    Message = "Vendor not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForVendor.Data.IsActive = !checkForVendor.Data.IsActive;
            var updateResult = await _repositoryManager.Vendor.UpdateVendor(checkForVendor.Data, true);

            return new ServiceResponseModel<GetVendorDto>()
            {
                Data = mapper.Map<GetVendorDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetVendorDto>> UpdateVendor(string vendorId, UpdateVendorDto model)
        {
            var checkForVendor = await _repositoryManager.Vendor.GetVendor(vendorId, true);

            if (checkForVendor.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetVendorDto>()
                {
                    Message = "Vendor does not exist",
                    Status = ResponseStatus.NotFound
                };
            }
          
            checkForVendor.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForVendor.Data.Name : model.Name;
            checkForVendor.Data.RestaurantId = String.IsNullOrWhiteSpace(model.RestaurantId) ? checkForVendor.Data.RestaurantId : model.RestaurantId;
            checkForVendor.Data.PhoneNumber = String.IsNullOrWhiteSpace(model.PhoneNumber) ? checkForVendor.Data.PhoneNumber : model.PhoneNumber;
            checkForVendor.Data.Website = String.IsNullOrWhiteSpace(model.Website) ? checkForVendor.Data.Website : model.Website;
            checkForVendor.Data.Address = String.IsNullOrWhiteSpace(model.Address) ? checkForVendor.Data.Address : model.Address;
            checkForVendor.Data.City = String.IsNullOrWhiteSpace(model.City) ? checkForVendor.Data.City : model.City;
            checkForVendor.Data.State = String.IsNullOrWhiteSpace(model.State) ? checkForVendor.Data.State : model.State;
            checkForVendor.Data.Email = String.IsNullOrWhiteSpace(model.Email) ? checkForVendor.Data.Email : model.Email;
            checkForVendor.Data.Bank = String.IsNullOrWhiteSpace(model.Bank) ? checkForVendor.Data.Bank : model.Bank;
            checkForVendor.Data.AccountNumber= String.IsNullOrWhiteSpace(model.AccountNumber) ? checkForVendor.Data.AccountNumber : model.AccountNumber;
            checkForVendor.Data.Purpose = String.IsNullOrWhiteSpace(model.Purpose) ? checkForVendor.Data.Purpose : model.Purpose;
            checkForVendor.Data.SecondaryContact = String.IsNullOrWhiteSpace(model.SecondaryContact) ? checkForVendor.Data.SecondaryContact : model.SecondaryContact;
            checkForVendor.Data.SocialMediaHandle = String.IsNullOrWhiteSpace(model.SocialMediaHandle) ? checkForVendor.Data.SocialMediaHandle : model.SocialMediaHandle;
            checkForVendor.Data.NafdacRegistrationNumber = String.IsNullOrWhiteSpace(model.NafdacRegistrationNumber) ? checkForVendor.Data.NafdacRegistrationNumber : model.NafdacRegistrationNumber;
            checkForVendor.Data.NafdacRegistrationProof = String.IsNullOrWhiteSpace(model.NafdacRegistrationProof) ? checkForVendor.Data.NafdacRegistrationProof : model.NafdacRegistrationProof;
            checkForVendor.Data.CACRegistrationNumber = String.IsNullOrWhiteSpace(model.CACRegistrationNumber) ? checkForVendor.Data.CACRegistrationNumber : model.CACRegistrationNumber;
            checkForVendor.Data.CACRegistrationProof = String.IsNullOrWhiteSpace(model.CACRegistrationProof) ? checkForVendor.Data.CACRegistrationProof : model.CACRegistrationProof;
            checkForVendor.Data.MenuList = String.IsNullOrWhiteSpace(model.MenuList) ?  checkForVendor.Data.MenuList : model.MenuList;
            checkForVendor.Data.TaxIdentificationNumber = String.IsNullOrWhiteSpace(model.TaxIdentificationNumber) ? checkForVendor.Data.TaxIdentificationNumber : model.TaxIdentificationNumber;
            checkForVendor.Data.ProductCategory = String.IsNullOrWhiteSpace(model.ProductCategory) ? checkForVendor.Data.ProductCategory : model.ProductCategory;

            var rmv = await _repositoryManager.VendorItems.RemoveVendorItems(checkForVendor.Data.VendorItems);

            var vendorItems = new List<VendorItems>();
            
                foreach (var item in model.VendorItems)
                {
                    vendorItems.Add(new VendorItems ()
                    {
                        ItemId = item.ItemId,
                        VendorId = checkForVendor.Data.Id
                    });
                }
            

            checkForVendor.Data.VendorItems = vendorItems;

            var updateResult = await _repositoryManager.Vendor.UpdateVendor(checkForVendor.Data, true);


            return new ServiceResponseModel<GetVendorDto>()
            {
                Data = mapper.Map<GetVendorDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
