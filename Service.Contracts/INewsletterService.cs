using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface INewsletterService
    {
        Task<ServiceResponseModel<List<GetNewsletterDto>>> GetAllNewsletter(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetNewsletterDto>> GetNewsletter(string NewsletterId, bool trackChanges);

        Task<ServiceResponseModel<GetNewsletterDto>> AddNewsletter(AddNewsletterDto NewsletterDto, bool trackChanges);
        Task<ServiceResponseModel<GetNewsletterDto>> AddEmail(string newsletterId, UpdateNewsletterDto model);

        Task<ServiceResponseModel<GetNewsletterDto>> UpdateNewsletter(string NewsletterId, UpdateNewsletterDto model);

        Task<ServiceResponseModel<GetNewsletterDto>> ToggleNewsletter(string NewsletterId);
    }
}
