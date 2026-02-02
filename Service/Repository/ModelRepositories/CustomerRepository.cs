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
    internal class CustomerRepository : RepositoryBase<Customer>, ICustomerRepository
    {
        public CustomerRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<Customer>> AddCustomer(Customer Customer, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(Customer);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Customer>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == Customer.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Customer>()
                {
                    Message = "Failed to create Customer",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<Customer>> AddMultiCustomer(List<Customer> Customer, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(Customer);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Customer>()
                {
                    // Data = await ListAll(trackChanges)
                    // .FirstOrDefaultAsync(c => c.Id == Customer.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Customer>()
                {
                    Message = "Failed to create Customer",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<Customer>>> GetAllCustomer(bool trackChanges)
        {
            var Customer = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.User)
                .Include(c => c.Loyalty)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if(Customer.Count <= 0)
            {
                return new ServiceResponseModel<List<Customer>>()
                {
                    Message = "No content",
                    Data = new List<Customer>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<Customer>>()
                {
                    Status = ResponseStatus.Success,
                    Data = Customer,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<List<Customer>>> GetAllCustomerByRestaurant(string restaurantId, bool trackChanges)
        {
            var centers = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.User)
                .Include(c => c.Loyalty)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (centers.Count <= 0)
            {
                return new ServiceResponseModel<List<Customer>>()
                {
                    Message = "no content",
                    Status = ResponseStatus.NoContent,
                    Data = new List<Customer>()
                };
            }
            else
            {
                return new ServiceResponseModel<List<Customer>>()
                {
                    Message = "success",
                    Status = ResponseStatus.Success,
                    Data = centers
                };
            }
        }

        public async Task<ServiceResponseModel<Customer>> GetCustomer(string CustomerId, bool trackChanges)
        {
            var Customer = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.User)
                .Include(c => c.Loyalty)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Id == CustomerId);
               

            if(Customer is null)
            {
                return new ServiceResponseModel<Customer>()
                {
                    Message = "Customer not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Customer>()
                {
                    Data = Customer,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<Customer>> GetCustomerByEmail(string Email, bool trackChanges)
        {
            var customer = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.User)
                .Include(c => c.Loyalty)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.Email == Email);
               

            if(customer is null)
            {
                return new ServiceResponseModel<Customer>()
                {
                    Message = "Customer not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Customer>()
                {
                    Data = customer,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<Customer>> GetCustomerByPhone(string restaurantId, string phone, bool trackChanges)
        {
            var customer = await ListAll(trackChanges)
                .Include(c => c.Restaurant)
                .Include(c => c.User)
                .Include(c => c.Loyalty)
                .Where(c => c.RestaurantId == restaurantId)
                .OrderByDescending(c => c.DateCreated)
                .FirstOrDefaultAsync(c => c.PhoneNumber == phone);
               

            if(customer is null)
            {
                return new ServiceResponseModel<Customer>()
                {
                    Message = "Customer not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Customer>()
                {
                    Data = customer,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public IQueryable<Customer> ListAllCustomer (bool trackChanges)
        {
            return ListAll(trackChanges);
               
        }

        public async Task<ServiceResponseModel<bool>> RemoveCustomer(Customer Customer)
        {
            if(!await Delete(Customer))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Customer"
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

        public async Task<ServiceResponseModel<Customer>> UpdateCustomer(Customer newCustomer, bool trackChanges)
        {
            await Update(newCustomer);
            return await GetCustomer(newCustomer.Id, trackChanges);
        }
    }
}
