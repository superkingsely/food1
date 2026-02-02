using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface ITaxService
    {
        Task<ServiceResponseModel<List<GetTaxDto>>> GetAllTax(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetTaxDto>> GetTax(string taxId, bool trackChanges);

        Task<ServiceResponseModel<GetTaxDto>> AddTax(AddTaxDto taxDto, bool trackChanges);

        Task<ServiceResponseModel<GetTaxDto>> UpdateTax(string taxId, UpdateTaxDto model);

        Task<ServiceResponseModel<GetTaxDto>> ToggleTax(string taxId);
    }
}
