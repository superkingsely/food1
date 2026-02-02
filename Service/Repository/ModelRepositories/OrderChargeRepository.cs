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
    internal class OrderChargeRepository : RepositoryBase<OrderCharge>, IOrderChargeRepository
    {
        public OrderChargeRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<OrderCharge>> AddOrderCharge(OrderCharge orderCharge, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(orderCharge);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<OrderCharge>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == orderCharge.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<OrderCharge>()
                {
                    Message = "Failed to create OrderCharge",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<OrderCharge>>> GetAllOrderCharge(bool trackChanges)
        {
            var orderCharge = await ListAll(trackChanges)
                .Include( c=> c.ChargeSources)
                .ThenInclude( c=> c.Source)
                .Include(c => c.ChargeType)
                .Include(c => c.Restaurant)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.ChargeServices)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orderCharge.Count <= 0)
            {
                return new ServiceResponseModel<List<OrderCharge>>()
                {
                    Message = "No content",
                    Data = new List<OrderCharge>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<OrderCharge>>()
                {
                    Status = ResponseStatus.Success,
                    Data = orderCharge,
                    Message = "success"
                };
            }
        }
        public async Task<ServiceResponseModel<List<OrderCharge>>> GetAllOrderChargesByRestaurant(string restaurantId, bool trackChanges)
        {
            var OrderCharges = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId )
                .Include(c => c.Restaurant)
                .Include( c=> c.ChargeSources)
                .ThenInclude( c=> c.Source)
                .Include(c => c.ChargeType)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.ChargeServices)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (OrderCharges.Count <= 0)
            {
                return new ServiceResponseModel<List<OrderCharge>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<OrderCharge>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<OrderCharge>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = OrderCharges
                };
            }
        }

        public async Task<ServiceResponseModel<List<OrderCharge>>> GetAllOrderChargesByRevCenter(string revCenterId, bool trackChanges)
        {
            var orderCharges = await ListAll(trackChanges)
            .Where(c => c.IsActive)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revCenterId))
                .Include(c => c.Restaurant)
                .Include( c=> c.ChargeSources)
                .ThenInclude( c=> c.Source)
                .Include(c => c.ChargeType)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.ChargeServices)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orderCharges.Count <= 0)
            {
                return new ServiceResponseModel<List<OrderCharge>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<OrderCharge>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<OrderCharge>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orderCharges
                };
            }
        }

        public async Task<ServiceResponseModel<List<OrderCharge>>> GetActiveOrderChargesByRevCenter(string restaurantId, string revCenterId, string sourceId, bool trackChanges)
        {
            var orderCharges = await ListAll(trackChanges)
                .Where(c => c.IsActive)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.RevenueCenters.Any(c => c.RevenueCenterId == revCenterId))
                //.Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revCenterId))
                .Include(c => c.ChargeSources.Where(c => c.SourceId == sourceId))
                .Include(c => c.Restaurant)
                .Include( c=> c.ChargeSources)
                .ThenInclude( c=> c.Source)
                .Include(c => c.ChargeType)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.ChargeServices)
                .Where(c => c.ExpiryDate >= DateTime.UtcNow)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orderCharges.Count <= 0)
            {
                return new ServiceResponseModel<List<OrderCharge>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<OrderCharge>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<OrderCharge>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orderCharges
                };
            }
        }

        public async Task<ServiceResponseModel<List<OrderCharge>>> WhatsappActiveChargesByRevCenter(string restaurantId, string revCenterId, string sourceId, string serviceType, bool trackChanges)
        {
            var orderCharges = await ListAll(trackChanges)
                .Where(c => c.IsActive)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.RevenueCenters.Any(c => c.RevenueCenterId == revCenterId))
                .Where(c => c.ChargeServices.Any(c => c.ServiceType == serviceType))
                //.Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revCenterId))
                .Include(c => c.ChargeSources.Where(c => c.SourceId == sourceId))
                .Include(c => c.ChargeServices.Where(c => c.ServiceType == serviceType))
                .Include(c => c.Restaurant)
                .Include(c => c.ChargeSources)
                .ThenInclude(c => c.Source)
                .Include(c => c.ChargeType)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.ChargeServices)
                .Where(c => c.ExpiryDate >= DateTime.UtcNow)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orderCharges.Count <= 0)
            {
                return new ServiceResponseModel<List<OrderCharge>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<OrderCharge>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<OrderCharge>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orderCharges
                };
            }
        }

        public async Task<ServiceResponseModel<List<OrderCharge>>> GetAllOrderChargesBySource(string restaurantId, string revCenterId, string sourceId, bool trackChanges)
        {
            var orderCharges = await ListAll(trackChanges)
            .Where(c => c.IsActive)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.RevenueCenters.Where(c => c.RevenueCenterId == revCenterId))
                //.Where(c=> c.EffectiveDay == DateTime.Today.DayOfWeek)
                .Include(c => c.ChargeSources.Where(c => c.SourceId == sourceId))
                .Include(c => c.Restaurant)
                .Include(c => c.ChargeSources)
                .ThenInclude(c => c.Source)
                .Include(c => c.ChargeType)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.ChargeServices)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orderCharges.Count <= 0)
            {
                return new ServiceResponseModel<List<OrderCharge>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<OrderCharge>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<OrderCharge>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orderCharges
                };
            }
        }

        public async Task<ServiceResponseModel<OrderCharge>> GetOrderCharge(string orderChargeId, bool trackChanges)
        {
            //var orderCharge = await FindByCondition(c => c.Id == orderChargeId, trackChanges);
            var orderCharge = await ListAll(trackChanges)
                //.Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.Restaurant)
                .Include(c => c.ChargeType)
                .Include( c=> c.ChargeSources)
                .ThenInclude( c=> c.Source)
                .Include(c => c.RevenueCenters)
                .ThenInclude(c => c.RevenueCenter)
                .Include(c => c.ChargeServices)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == orderChargeId);


            if (orderCharge is null)
            {
                return new ServiceResponseModel<OrderCharge>()
                {
                    Message = "OrderCharge not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<OrderCharge>()
                {
                    Data = orderCharge,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveOrderCharge(OrderCharge orderCharge)
        {
            if (!await Delete(orderCharge))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "Failed to Delete OrderCharge"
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

        public async Task<ServiceResponseModel<OrderCharge>> UpdateOrderCharge(OrderCharge newOrderCharge, bool trackChanges)
        {
            await Update(newOrderCharge);
            return await GetOrderCharge(newOrderCharge.Id, trackChanges);
        }
    }
}
