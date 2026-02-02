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
    public class TaxService : ITaxService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public TaxService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetTaxDto>> AddTax(AddTaxDto taxDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(taxDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetTaxDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            
            var taxToAdd = new Tax()
            {
                Amount = taxDto.Amount,
                Name = taxDto.Name,
                RestaurantId = taxDto.RestaurantId
            };

            var revsToAdd = new List<TaxRevenueCenter>();

            foreach (var item in taxDto.RevenueCenters)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(item.RevenueCenterId, trackChanges);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetTaxDto>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                revsToAdd.Add(new TaxRevenueCenter()
                {
                   TaxId = taxToAdd.Id,
                   RevenueCenterId = item.RevenueCenterId
                });

            }

            taxToAdd.RevenueCenters = revsToAdd;

            var createResult = await _repositoryManager.Tax
                .AddTax(taxToAdd, trackChanges);

            return new ServiceResponseModel<GetTaxDto>()
            {
                Data = mapper.Map<GetTaxDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetTaxDto>>> GetAllTax(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetTaxDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var tax = await _repositoryManager.Tax
                .GetAllTax(restaurantId, false);

            return new ServiceResponseModel<List<GetTaxDto>>()
            {
                Data = mapper.Map<List<GetTaxDto>>(tax.Data),
                Message = tax.Message,
                Status = tax.Status
            };
        }
        

        public async Task<ServiceResponseModel<GetTaxDto>> GetTax(string taxId, bool trackChanges)
        {
            var result = await _repositoryManager.Tax.GetTax(taxId, trackChanges);

            return new ServiceResponseModel<GetTaxDto>()
            {
                Data = mapper.Map<GetTaxDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetTaxDto>> ToggleTax(string taxId)
        {
            var checkForTax = await _repositoryManager.Tax.GetTax(taxId, true);

            if (checkForTax.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetTaxDto>()
                {
                    Message = "Tax not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForTax.Data.IsActive = !checkForTax.Data.IsActive;
            var updateResult = await _repositoryManager.Tax.UpdateTax(checkForTax.Data, true);

            return new ServiceResponseModel<GetTaxDto>()
            {
                Data = mapper.Map<GetTaxDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetTaxDto>> UpdateTax(string taxId, UpdateTaxDto model)
        {
            var checkForTax = await _repositoryManager.Tax.GetTax(taxId, true);

            if (checkForTax.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetTaxDto>()
                {
                    Message = "Tax does not exist",
                    Status = ResponseStatus.NotFound
                };
            }
          
            checkForTax.Data.Amount = model.Amount;
            checkForTax.Data.Name = model.Name;

            var taxesToDelete = await _repositoryManager.TaxRevenueCenter.RemoveTaxRevenueCenters(checkForTax.Data.RevenueCenters);

            var taxesToAdd = new List<TaxRevenueCenter>();

            foreach (var source in model.RevenueCenters)
            {
                var revenueCenter = await _repositoryManager.RevenueCenter.GetRevenueCenter(source.RevenueCenterId, true);
                if (revenueCenter.Status == ResponseStatus.NotFound)
                {
                    return new ServiceResponseModel<GetTaxDto>()
                    {
                        Message = "RevenueCenter Does Not Exist",
                        Status = ResponseStatus.NotFound
                    };
                }

                taxesToAdd.Add(new TaxRevenueCenter()
                {
                    TaxId = checkForTax.Data.Id,
                    RevenueCenterId = source.RevenueCenterId

                });

            }

            checkForTax.Data.RevenueCenters = taxesToAdd;

            var updateResult = await _repositoryManager.Tax.UpdateTax(checkForTax.Data, true);


            return new ServiceResponseModel<GetTaxDto>()
            {
                Data = mapper.Map<GetTaxDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
