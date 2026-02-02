using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ModelRepositories
{
    public class OrderRepository : RepositoryBase<Order>, IOrderRepository
    {
        public OrderRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }

        public async Task<ServiceResponseModel<Order>> AddOrder(Order order, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(order);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Order>()
                {
                    Data = await ListAll(trackChanges)
                    .Include(c => c.Items)
                    .ThenInclude(c => c.ItemPreparationArea)
                    .FirstOrDefaultAsync(c => c.Id == order.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Order>()
                {
                    Message = "Failed to create Order",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<Order>> AddMultipleOrders(List<Order> tables, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(tables);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Order>()
                {
                    // Data = await ListAll(trackChanges)
                    // .ToListAsync(),
                    Status = ResponseStatus.Success,
                    Message = "Orders Created Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<Order>()
                {
                    Message = "Failed to create Order",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> GetAllOrders(bool trackChanges)
        {
            var orders = await ListAll(trackChanges)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where(c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Driver)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .OrderByDescending(c => c.DateCreated)
                .Include(c => c.PriceList)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> GetAllByRestaurant(string restaurantId, bool trackChanges)
        {
            var orders = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public IQueryable<Order> ByRestaurant(string restaurantId, bool trackChanges)
        {
            return ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Where( c => c.IsPaid == true)
                .Where( c => c.HasRefunds == false)
                .Where(c => c.IsVoid == false)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated);

        }

        public IQueryable<Order> RevenueReport(DateFilter model, string restaurantId, string revenueCenterId, bool trackChanges)
        {
            return ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .Where( c => c.IsPaid == true)
                .Where( c => c.HasRefunds == false)
                .Where(c => c.IsVoid == false)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated);

        }


        public IQueryable<Order> DailyByRestaurant(string restaurantId, bool trackChanges)
        {
            var date = new TimeSpan(23, 59, 59);
            return ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.DateCreated >= c.Restaurant.StartTime && c.DateCreated <= c.Restaurant.EndTime + date)
                .Where( c => c.IsPaid == true)
                .Where( c => c.HasRefunds == false)
                .Where(c => c.IsVoid == false)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated);

        }

        public IQueryable<Order> ListAllSales(bool trackChanges)
        {
            return ListAll(trackChanges);
        }


        public IQueryable<Order> Revenue(DateFilter model, string restaurantId, bool trackChanges)
        {
            return ListAll(trackChanges)
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.IsPaid == true)
                .Where(c => c.HasRefunds == false)
                .Where(c => c.HasBeenRefunded == false)
                .Where(c => c.IsRefundOrder == false)
                .Where(c => c.IsVoid == false)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Items.Where(c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated);

        }
        
        public IQueryable <Order> GetDailyAmount(string staffId, string revenueCenterId, bool trackChanges)
        {
            return ListAll(trackChanges)
                .Where(c => c.CreatedById == staffId)
                .Where(c => c.IsPaid == true)
                .Where(c => c.HasRefunds == false)
                .Where(c => c.IsRefundOrder == false)
                .Where(c => c.HasBeenRefunded == false)
                .Where(c => c.RevenueCenterId == revenueCenterId)
                .Where(c => c.DateCreated.Date == DateTime.Today);
                //.Include(c => c.Taxes)
                //.ThenInclude(c => c.Tax)
                //.Include(c => c.Table)
                //.Include(c => c.PaymentChannels)
                //.Include(c => c.Charges)
                //.ThenInclude(c => c.OrderCharge)
                //.Include(c => c.Items)
                //.ThenInclude(c => c.Item)
                //.Include(c => c.Code);
                //.OrderByDescending(c => c.DateCreated);     
            
        }

        public IQueryable <Order> GetDailyBar(string staffId, bool trackChanges, bool isAdmin, string restaurantId)
        {
            // var dateFrom = DateTime.UtcNow.Date + new TimeSpan(04, 00, 00);
            // var dateTo = dateFrom + new TimeSpan(23, 59, 59);
            //var dateFrom = TimeSpan.FromDays(1);
            var date = new TimeSpan(23, 59, 59);

            return ListAll(trackChanges)
                .Where(c => (isAdmin == true && c.RestaurantId == restaurantId) || c.CreatedById == staffId)
                .Where(c => c.IsPaid == true)
                .Where(c => c.HasRefunds == false)
                .Where(c => c.IsRefundOrder == false)
                .Where(c => c.HasBeenRefunded == false)
                //.Where(c => c.RevenueCenterId == revenueCenterId)
                .Where(c => c.DateCreated >= c.Restaurant.StartTime && c.DateCreated <= c.Restaurant.EndTime + date);
                //.Include(c => c.Taxes)
                //.ThenInclude(c => c.Tax)
                //.Include(c => c.Table)
                //.Include(c => c.PaymentChannels)
                //.Include(c => c.Charges)
                //.ThenInclude(c => c.OrderCharge)
                //.Include(c => c.Items)
                //.ThenInclude(c => c.Item)
                //.Include(c => c.Code);
                //.OrderByDescending(c => c.DateCreated);     
            
        }

        public IQueryable <Order> GetDailyBarFilter(DateFilter model, string staffId, bool trackChanges, bool isAdmin, string restaurantId)
        {
            // var dateFrom = DateTime.UtcNow.Date + new TimeSpan(04, 00, 00);
            // var dateTo = dateFrom + new TimeSpan(23, 59, 59);
            //var dateFrom = TimeSpan.FromDays(1);
            var date = new TimeSpan(23, 59, 59);

            return ListAll(trackChanges)
                .Where(c => (isAdmin == true && c.RestaurantId == restaurantId) || c.CreatedById == staffId)
                .Where(c => c.IsPaid == true)
                .Where(c => c.HasRefunds == false)
                .Where(c => c.IsRefundOrder == false)
                .Where(c => c.HasBeenRefunded == false)
                //.Where(c => c.RevenueCenterId == revenueCenterId)
                .Where(c => c.DateCreated >= model.DateFrom && c.DateCreated <= model.DateTo);
                //.Include(c => c.Taxes)
                //.ThenInclude(c => c.Tax)
                //.Include(c => c.Table)
                //.Include(c => c.PaymentChannels)
                //.Include(c => c.Charges)
                //.ThenInclude(c => c.OrderCharge)
                //.Include(c => c.Items)
                //.ThenInclude(c => c.Item)
                //.Include(c => c.Code);
                //.OrderByDescending(c => c.DateCreated);     
            
        }

        public IQueryable <Order> POSReport(DateFilter model,string staffId, string revenueCenterId, bool trackChanges)
        {
            return ListAll(trackChanges)
                .Where(c => c.CreatedById == staffId)
                .Where(c => c.IsPaid == true)
                .Where(c => c.RevenueCenterId == revenueCenterId)
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Table);
                //.Where(c => c.DateCreated.Date == DateTime.Today);
                //.Include(c => c.Taxes)
                //.ThenInclude(c => c.Tax)
                //.Include(c => c.Table)
                //.Include(c => c.PaymentChannels)
                //.Include(c => c.Charges)
                //.ThenInclude(c => c.OrderCharge)
                //.Include(c => c.Items)
                //.ThenInclude(c => c.Item)
                //.Include(c => c.Code);
                //.OrderByDescending(c => c.DateCreated);     
            
        }

        public IQueryable<Order> SalesByIndividualReport (string restaurantId, bool trackChanges)
        {
            return ListAll(trackChanges)
                //.Where(c => c.DateCreated == DateTime.Today)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.CreatedBy)
                .Include(c => c.VoidedBy)
                .Include(c => c.Code)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.RevenueCenter)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated);

        }

        public IQueryable<Order> RefundOrders (DateFilter model, string restaurantId, string revenueCenterId, bool trackChanges)
        {
            return ListAll(trackChanges)
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value <= c.DateCreated  && model.DateTo.Value >= c.DateCreated)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
                .Where(c => c.HasBeenRefunded == true)
                .Where(c => c.HasRefunds == true)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                //.Include(c => c.Items)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated);

        }

        public IQueryable<Order> OrderSessions (string restaurantId, bool trackChanges)
        {
            return ListAll(trackChanges)
                //.Where(c => c.DateCreated == DateTime.Today)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => c.IsVoid == false)
                .Where(c => c.HasRefunds == false)
                .Where(c => c.IsRefundOrder == false)
                .Where(c => c.HasBeenRefunded == false)
                //.Where(c => c.IsPaid == true)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.Transaction.TransactionChannels)
                .Include(c => c.Transaction.TransactionChannels.Where(c => c.TransactionType == TransactionType.Credit.ToString()))
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated);

        }

        public IQueryable<Order> OrdersByTable(string restaurantId, bool trackChanges)
        {
            return ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                // .Where(c => c.TableId == tableId)
                // .Where(c => c.OrderType == OrderType.FineDining.ToString())
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated);

        }

        public async Task<ServiceResponseModel<List<Order>>> GetAllOrdersByPhone(DateFilter model, string restaurantId, string phoneNumber, bool trackChanges)
        {
            var orders = await ListAll(trackChanges)
                .Where(c => c.MemberPhoneNo == phoneNumber && c.RestaurantId == restaurantId)
                .Where(c => c.IsPaid == true)
                .Where(c => c.IsRefundOrder == false)
                .Where(c => c.HasRefunds == false)
                .Where(c => c.HasBeenRefunded == false)
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value <= c.DateCreated && model.DateTo.Value >= c.DateCreated)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> GetAllOrdersByMember(DateFilter model, string restaurantId, string memberId, bool trackChanges)
        {
            var orders = await ListAll(trackChanges)
                .Where(c => c.MemberId == memberId && c.RestaurantId == restaurantId)
                .Where(c => c.IsPaid == false)
                .Where(c => c.IsRefundOrder == false)
                .Where(c => c.HasRefunds == false)
                .Where(c => c.HasBeenRefunded == false)
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value <= c.DateCreated && model.DateTo.Value >= c.DateCreated)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> GetSynergyMemberOrders(DateFilter model, string restaurantId, bool trackChanges)
        {
            var orders = await ListAll(trackChanges)
                .Where(c => !(string.IsNullOrEmpty(c.MemberId)) && c.RestaurantId == restaurantId)
                .Where(c => c.IsPaid == true)
                .Where(c => c.IsRefundOrder == false)
                .Where(c => c.HasRefunds == false)
                .Where(c => c.HasBeenRefunded == false)
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value <= c.DateCreated && model.DateTo.Value >= c.DateCreated)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> GetAllOrdersByStaff(DateTimeFilter model, string staffId, bool trackChanges)
        {
            var orders = await ListAll(trackChanges)
                .Where(c => c.CreatedById == staffId)
                .Where(c => c.IsPaid == true)
                //.Where(c => c.Table.RevenueCenterId == revenueCenterId)
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value <= c.DateCreated && model.DateTo.Value >= c.DateCreated)
                //.Where(c => (model.TimeFrom == null || model.TimeTo == null) || model.TimeFrom.Value <= c.DateCreated && model.TimeTo.Value >= c.DateCreated)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> POSGetAllOrdersByStaff(DateFilter model, string staffId, bool trackChanges)
        {
            var orders = await ListAll(trackChanges)
                .Where(c => c.CreatedById == staffId)
                .Where(c => c.IsPaid == true)
                //.Where(c => c.Table.RevenueCenterId == revenueCenterId)
                // .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value.Date <= c.DateCreated.Date && model.DateTo.Value.Date >= c.DateCreated.Date 
                // && model.DateFrom.Value.AddHours(+1).Hour <= c.DateCreated.Hour && model.DateTo.Value.Hour >= c.DateCreated.Hour)
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value <= c.DateCreated && model.DateTo.Value >= c.DateCreated)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> KdsOrders(string restaurantId, string revCenterId, bool trackChanges)
        {
            var today = DateTime.UtcNow.Date;
            var span = today.AddHours(-2);
            var timeSpan = today.AddDays(1);
            var orders = await ListAll(trackChanges)
                .Where(c => c.IsPaid == true)
                //.Where(c => c.DateCreated.Date >= today)
                .Where(c => span <= c.DateCreated && timeSpan >= c.DateCreated)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => string.IsNullOrEmpty(revCenterId) || c.RevenueCenterId == revCenterId)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where(c => c.IsActive == true))
                .Include(c => c.Driver)
                //.Include(c => c.Items.Where(c => c.Item.ItemType == ItemType.AtSale.ToString()))
                //.Include(c => c.Items.Where(c => c.Order.Source.Name.Trim() == "Web" || c.Order.Source.Name.Trim() == "Whatsapp"))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.PriceList)
                .Include(c => c.Source)
                .OrderBy(c => c.DateCreated)
                //.Take(50)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> DailyOrders(string restaurantId, string revCenterId, bool trackChanges)
        {
            var today = DateTime.UtcNow.Date;
            var span = today.AddHours(-1);
            var timeSpan = today.AddDays(1);
            var orders = await ListAll(trackChanges)
                //.Where(c => c.IsPaid == true)
                //.Where(c => c.DateCreated.Date >= today)
                .Where(c => span <= c.DateCreated && timeSpan >= c.DateCreated)
                .Where(c => c.RestaurantId == restaurantId)
                .Where(c => string.IsNullOrEmpty(revCenterId) || c.RevenueCenterId == revCenterId)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where(c => c.IsActive == true))
                .Include(c => c.Driver)
                //.Include(c => c.Items.Where(c => c.Item.ItemType == ItemType.AtSale.ToString()))
                //.Include(c => c.Items.Where(c => c.Order.Source.Name.Trim() == "Web" || c.Order.Source.Name.Trim() == "Whatsapp"))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.PriceList)
                .Include(c => c.Source)
                .OrderBy(c => c.DateCreated)
                //.Take(50)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> GetAllOrdersByCustomer(DateFilter model, string phoneNumber, bool trackChanges)
        {
            var orders = await ListAll(trackChanges)
                .Where(c => c.PhoneNumber == phoneNumber)
                .Where(c => c.IsPaid == true)
                .Where(c => c.Source.Name == Sources.Web.ToString())
                .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value <= c.DateCreated && model.DateTo.Value >= c.DateCreated)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where(c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        // public async Task<ServiceResponseModel<List<Order>>> GetAllOrdersByStaff(DateFilter model, string staffId, bool trackChanges)
        // {
        //     var orders = await ListAll(trackChanges)
        //         .Where(c => c.CreatedById == staffId)
        //         .Where(c => c.IsPaid == true )
        //         //.Where(c => c.Table.RevenueCenterId == revenueCenterId)
        //         .Where(c => c.DateCreated == DateTime.Today)
        //         .Include(c => c.Taxes)
        //         .ThenInclude(c => c.Tax)
        //         .Include(c => c.Table)
        //         .Include(c => c.PaymentChannels)
        //         .Include(c => c.Charges)
        //         .ThenInclude(c => c.OrderCharge)
        //         .Include(c => c.Items.Where( c => c.IsActive == true))
        //         .Include(c => c.Items)
        //         .ThenInclude(c => c.Item)
        //         .Include(c => c.Items)
        //         .ThenInclude(c => c.ItemPreparationArea)
        //         .Include(c => c.CreatedBy)
        //         .Include(c => c.Code)
        //         .Include(c => c.RevenueCenter)
        //         .OrderByDescending(c => c.DateCreated)
        //         .ToListAsync();

        //     if (orders.Count <= 0)
        //     {
        //         return new ServiceResponseModel<List<Order>>()
        //         {
        //             Message = "no content",
        //             Status = ResponseStatus.NoContent,
        //             Data = new List<Order>()
        //         };
        //     }
        //     else
        //     {
        //         return new ServiceResponseModel<List<Order>>()
        //         {
        //             Message = "success",
        //             Status = ResponseStatus.Success,
        //             Data = orders
        //         };
        //     }
        // }

        public async Task<ServiceResponseModel<Order>>RestaurantInvoice(string restaurantId, bool trackChanges)
        {
            var order = await ListAll(trackChanges)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .OrderByDescending(c => c.DateCreated)
                // .Where(c => c.IsPaid == true)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .FirstOrDefaultAsync(c => c.RestaurantId == restaurantId &&   c.IsPaid == true);
                //.ToListAsync();

            if (order == null)
            {
                return new ServiceResponseModel<Order>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    //Data = orders
                };
            }
            else
            {
                return new ServiceResponseModel<Order>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = order
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> GetAllPaidOrders(string revenueCenterId, bool trackChanges)
        {
            var orders = await ListAll(trackChanges)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .OrderByDescending(c => c.DateCreated)
                .Where(c => c.Table.RevenueCenterId == revenueCenterId)
                .Where(c => c.IsPaid == true)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> GetAllPaidWebOrders(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var date = new TimeSpan(23, 59, 59);
            var orders = await ListAll(trackChanges)
            .Where(c => c.RestaurantId == restaurantId)
            .Where(c => c.Source.Name == Sources.Web.ToString())
            .Where(c => (string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId))
            .Where(c => c.DateCreated >= c.Restaurant.StartTime && c.DateCreated <= c.Restaurant.EndTime + date)
                .Where(c => c.IsPaid == true)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.Source)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> GetAllOnlineOrders(DateFilter model, string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var date = new TimeSpan(23, 59, 59);
            var orders = await ListAll(trackChanges)
            .Where(c => c.RestaurantId == restaurantId)
            .Where(c => c.Source.Name == Sources.Web.ToString() || c.Source.Name == Sources.CallCenter.ToString() || c.Source.Name == Sources.Whatsapp.ToString())
            .Where(c => string.IsNullOrEmpty(revenueCenterId) || c.RevenueCenterId == revenueCenterId)
            .Where(c => (model.DateFrom == null || model.DateTo == null) || model.DateFrom.Value <= c.DateCreated && model.DateTo.Value >= c.DateCreated)
            //.Where(c => c.DateCreated >= c.Restaurant.StartTime && c.DateCreated <= c.Restaurant.EndTime + date)
                .Where(c => c.IsPaid == true)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.Source)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> GetAllReadyOrders(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var today = DateTime.UtcNow.Date;
            var span = today.AddHours(-2);
            var timeSpan = today.AddDays(1);
            var orders = await ListAll(trackChanges)
                .Where(c => c.IsPaid == true)
                .Where(c => span <= c.DateCreated && timeSpan >= c.DateCreated)
                .Where(c => c.OrderStatus == OrderStatus.Ready)
                .Where(c => c.RevenueCenterId == revenueCenterId)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where(c => c.IsActive == true))
                .Include(c => c.Driver)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.PriceList)
                .Include(c => c.Source)
                .OrderBy(c => c.DateCreated)
                .Take(50)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> GetNonReadyOrders(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            var today = DateTime.UtcNow.Date;
            var span = today.AddHours(-2);
            var timeSpan = today.AddDays(1);
            var orders = await ListAll(trackChanges)
                .Where(c => c.IsPaid == true)
                .Where(c => span <= c.DateCreated && timeSpan >= c.DateCreated)
                .Where(c => c.OrderStatus != OrderStatus.Ready)
                .Where(c => c.RevenueCenterId == revenueCenterId)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where(c => c.IsActive == true))
                .Include(c => c.Driver)
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.PriceList)
                .Include(c => c.Source)
                .OrderBy(c => c.DateCreated)
                .Take(50)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> GetAllUnpaidOrders(string revenueCenterId, bool trackChanges)
        {
            //var sunday = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek).ToUniversalTime();
            var sunday = DateTime.Today.AddDays(-3).ToUniversalTime();
            //var date = new TimeSpan(167, 59, 59);
            var orders = await ListAll(trackChanges)
                .Where(c => c.IsPaid == false)
                .Where(c => c.IsVoid == false)
                .Where(c => c.OrderStatus != OrderStatus.Void)
                .Where(c => c.RevenueCenterId == revenueCenterId)
                .Where(c => c.DateCreated >= sunday && c.DateCreated <= DateTime.UtcNow)
                .Include(c => c.Table)
                .Include(c => c.CreatedBy)
                .Include(c => c.Items.Where(c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }


        public async Task<ServiceResponseModel<List<Order>>> GetAllUnpaidOrdersByRestaurant(string restaurantId, bool trackChanges)
        {

            var orders = await ListAll(trackChanges)
                .Where(c => c.IsPaid == false)
                .Where(c => c.IsVoid == false)
                .Where(c => c.OrderStatus != OrderStatus.Void)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.Table)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.CreatedBy)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where(c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Source)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }


        public async Task<ServiceResponseModel<List<Order>>> GetAllUnpaidOrdersByStaff(string revenueCenterId,string staffId, bool trackChanges)
        {
            var orders = await ListAll(trackChanges)
                .Where(c => c.IsPaid == false)
                .Where(c => c.IsVoid == false)
                .Where(c => c.OrderStatus != OrderStatus.Void)
                .Where(c => c.RevenueCenterId == revenueCenterId)
                .Where(c => c.CreatedById == staffId)
                .Include(c => c.Table)
                .Include(c => c.CreatedBy)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> ListAllOrdersByTableId(string tableId, string revenueCenterId, bool trackChanges)
        {
            var orders = await ListAll(trackChanges)
                .Where(c => c.TableId == tableId)
                .Where(c => c.Table.RevenueCenterId == revenueCenterId)
                .Include(c => c.CreatedBy)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> ListAllOrdersByRevCenter(string revenueCenterId, bool trackChanges)
        {
            var orders = await ListAll(trackChanges)
                .Where(c => c.Table.RevenueCenterId == revenueCenterId)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.PaymentChannels)
                //.ThenInclude(c => c.OrderPaymentChannel)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public async Task<ServiceResponseModel<List<Order>>> PayoutOrders(string resId, string revenueCenterId, bool trackChanges)
        {
            var orders = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == resId && c.RevenueCenterId == revenueCenterId)
                .Where(c => c.DateCreated.Date == DateTime.UtcNow.Date)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (orders.Count <= 0)
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Order>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Order>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = orders
                };
            }
        }

        public IQueryable<Order> KdsSearch(string restaurantId, string revenueCenterId, bool trackChanges)
        {
            return ListAll(trackChanges)
                .Where(c => c.IsPaid == true)
                .Where(c => c.RevenueCenterId == revenueCenterId && c.RestaurantId == restaurantId)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.PaymentChannels)
                //.ThenInclude(c => c.OrderPaymentChannel)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where(c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated);

            
        }


        public async Task<ServiceResponseModel<Order>> GetByTransaction(string transactionId, bool trackChanges)
        {
            var order = await ListAll(trackChanges)
                .Where(c => c.IsActive)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                //.ThenInclude(c => c.OrderPaymentChannel)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where(c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item).Where(c => c.IsActive == true)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.Source)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.Transaction)
                .Include(c => c.PriceList)
                .Include(c => c.Restaurant)
                .Include(c => c.Driver)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.TransactionId == transactionId);

            if (order is null)
            {
                return new ServiceResponseModel<Order>()
                {
                    Message = "Order not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Order>()
                {
                    Data = order,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        //Fetch Order By Email For Assign DVA WebHook
        public async Task<ServiceResponseModel<Order>> GetByEmail(string email, bool trackChanges)
        {
            var order = await ListAll(trackChanges)
                .Where(c => c.IsActive)
                .Include(c => c.Items.Where(c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item).Where(c => c.IsActive == true)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.CreatedBy)
                .Include(c => c.Transaction)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .LastOrDefaultAsync(c => c.Email == email);

            if (order is null)
            {
                return new ServiceResponseModel<Order>()
                {
                    Message = "Order not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Order>()
                {
                    Data = order,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<Order>> GetOrder(string orderId, bool trackChanges)
        {
            //var order = await FindByCondition(c => c.Id == orderId, trackChanges)
            var order = await ListAll(trackChanges)
                //.Include(c => c.IsActive)
                .Include(c => c.Restaurant)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                //.ThenInclude(c => c.OrderPaymentChannel)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where(c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item).Where(c => c.IsActive == true)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.Source)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemClass)
                .Include(c => c.Transaction)
                .Include(c => c.PriceList)
                .Include(c => c.Driver)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == orderId);

            if (order is null)
            {
                return new ServiceResponseModel<Order>()
                {
                    Message = "Order not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Order>()
                {
                    Data = order,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<Order>> GetOrderBySlug(string slug, bool trackChanges)
        {
            var order = await ListAll(trackChanges)
                .Include(c => c.Taxes)
                .ThenInclude(c => c.Tax)
                .Include(c => c.Table)
                .Include(c => c.PaymentChannels)
                .Include(c => c.Charges)
                .ThenInclude(c => c.OrderCharge)
                .Include(c => c.Charges)
                .ThenInclude(c => c.ChargeType)
                .Include(c => c.Items.Where( c => c.IsActive == true))
                .Include(c => c.Items)
                .ThenInclude(c => c.Item).Where( c => c.IsActive == true)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPreparationArea)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemPackage)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemParent)
                .Include(c => c.Items)
                .ThenInclude(c => c.ItemRecipe)
                .Include(c => c.CreatedBy)
                .Include(c => c.Code)
                .Include(c => c.RevenueCenter)
                .Include(c => c.CustomChannels)
                .ThenInclude(c => c.CustomChannel)
                .Include(c => c.PriceList)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Slug == slug);

            if (order is null)
            {
                return new ServiceResponseModel<Order>()
                {
                    Message = "Order not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Order>()
                {
                    Data = order,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<Order>> Void(string orderId, bool trackChanges)
        {
            var order = await FindByCondition(c => c.Id == orderId, trackChanges);
            // var order = await ListAll(trackChanges)
            //     //.Include(c => c.IsActive)
            //     .Include(c => c.Taxes)
            //     .ThenInclude(c => c.Tax)
            //     .Include(c => c.Table)
            //     .Include(c => c.PaymentChannels)
            //     //.ThenInclude(c => c.OrderPaymentChannel)
            //     .Include(c => c.Charges)
            //     .ThenInclude(c => c.OrderCharge)
            //     .Include(c => c.Items)
            //     .ThenInclude(c => c.Item).Where( c => c.IsActive == true)
            //     .Include(c => c.Items)
            //     .ThenInclude(c => c.ItemPreparationArea)
            //    // .ThenInclude(c => c.IsActive)
            //     .Include(c => c.CreatedBy)
            //     .Include(c => c.Code)
            //     .Include(c => c.RevenueCenter)
            //     .OrderByDescending(c => c.DateCreated)
            //     .FirstOrDefaultAsync(c => c.Id == orderId);

            if (order is null)
            {
                return new ServiceResponseModel<Order>()
                {
                    Message = "Order not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Order>()
                {
                    Data = order,
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveOrder(Order order)
        {
            if (!await Delete(order))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "Failed to delete"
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

        public async Task<ServiceResponseModel<bool>> RemoveOrders(List<Order> orders)
        {
            if (!await DeleteRange(orders))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "Failed to delete"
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

        public async Task<ServiceResponseModel<Order>> UpdateOrder(Order newOrder, bool trackChanges)
        {
            await Update(newOrder);
            return await GetOrder(newOrder.Id, trackChanges);
        }

        public async Task<ServiceResponseModel<Order>> UpdateOrders(List<Order> newOrder)
        {
            if (!await UpdateRange(newOrder))
            {
                return new ServiceResponseModel<Order>()
                {
                    Status = ResponseStatus.Failed,
                    //Data = false,
                    Message = "Failed to delete"
                };
            }
            else
            {
                return new ServiceResponseModel<Order>()
                {
                    Status = ResponseStatus.Success,
                    Message = "success",
                    //Data = true
                };
            }

            // await UpdateRange(newOrder);
            // return await GetOrder(newOrder.Id, trackChanges);
        }

        // public async Task<ServiceResponseModel<Order>> UpdateOrders(List<Order> newOrder, bool trackChanges)
        // {
        //     await UpdateRange(newOrder);
        //     return await GetOrder(newOrder.Id, trackChanges);
        // }

        public async Task<Order> CodeExists(string code)
        {
            return await FindByCondition(c => c.Slug == code, true);
        }
    }
}
