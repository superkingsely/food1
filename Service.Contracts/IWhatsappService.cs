using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IWhatsappService
    {
        Task<bool> SendMessage(string businessId, SendWhatsappMessage message);
        Task<bool> SendText(string businessId, SendWhatsappText message);
        Task<bool> AddToCatalog(string businessId, List<AddToCatalogDto> items);
        Task<ServiceResponseModel<WhatsappResponseDto>> OnboardRestaurant(OnboardRestaurantDto item);
        Task<ServiceResponseModel<WhatsappResponseDto>> AddFeaturedItems(string businessId, AddWhatsappFeatureItems item);
        //Task<WhatsappResponseDto> OnboardRestaurant(OnboardRestaurantDto item);
        Task<bool> RemoveFromCatalog(string businessId, List<string> items);
        Task<ServiceResponseModel<WhatsappResponseDto>> EditCatalogItem(string businessId, string retailerId, AddToCatalogDto item);
        Task<ServiceResponseModel<List<FetchTemplateResponseDto>>> FetchTemplates(string businessId);
    }
}