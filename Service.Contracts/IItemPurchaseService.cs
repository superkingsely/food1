using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IItemPurchaseService
    {
        Task<ServiceResponseModel<List<GetItemPurchaseDto>>> GetAllItemPurchase();

        Task<ServiceResponseModel<GetItemPurchaseDto>> GetItemPurchase(string itemPurchaseId, bool trackChanges);

        Task<ServiceResponseModel<GetItemPurchaseDto>> AddItemPurchase(AddItemPurchaseDto itemPurchaseDto, bool trackChanges);

        //Task<ServiceResponseModel<GetItemPurchaseDto>> UpdateItemPurchase(string itemPurchaseId, UpdateItemPurchaseDto model);

        //Task<ServiceResponseModel<GetItemPurchaseDto>> ToggleItemPurchase(string itemPurchaseId);
    }
}
