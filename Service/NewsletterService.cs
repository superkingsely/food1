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
    public class NewsletterService : INewsletterService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public NewsletterService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetNewsletterDto>> AddNewsletter(AddNewsletterDto newsletterDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(newsletterDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetNewsletterDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            
            var newsletterToAdd = new Newsletter()
            {
                RestaurantId = newsletterDto.RestaurantId
            };

            var emailsToAdd = new List<EmailList>();

            foreach (var item in newsletterDto.Emails)
            {

                emailsToAdd.Add(new EmailList
                {
                    Email = item.Email
                });

            }

            newsletterToAdd.Emails = emailsToAdd;

            var createResult = await _repositoryManager.Newsletter
                .AddNewsletter(newsletterToAdd, trackChanges);

            return new ServiceResponseModel<GetNewsletterDto>()
            {
                Data = mapper.Map<GetNewsletterDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetNewsletterDto>>> GetAllNewsletter(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetNewsletterDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var newsletter = await _repositoryManager.Newsletter
                .GetAllNewsletter(restaurantId, false);

            return new ServiceResponseModel<List<GetNewsletterDto>>()
            {
                Data = mapper.Map<List<GetNewsletterDto>>(newsletter.Data),
                Message = newsletter.Message,
                Status = newsletter.Status
            };
        }
        

        public async Task<ServiceResponseModel<GetNewsletterDto>> GetNewsletter(string newsletterId, bool trackChanges)
        {
            var result = await _repositoryManager.Newsletter.GetNewsletter(newsletterId, trackChanges);

            return new ServiceResponseModel<GetNewsletterDto>()
            {
                Data = mapper.Map<GetNewsletterDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetNewsletterDto>> ToggleNewsletter(string newsletterId)
        {
            var checkForNewsletter = await _repositoryManager.Newsletter.GetNewsletter(newsletterId, true);

            if (checkForNewsletter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetNewsletterDto>()
                {
                    Message = "Newsletter not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForNewsletter.Data.IsActive = !checkForNewsletter.Data.IsActive;
            var updateResult = await _repositoryManager.Newsletter.UpdateNewsletter(checkForNewsletter.Data, true);

            return new ServiceResponseModel<GetNewsletterDto>()
            {
                Data = mapper.Map<GetNewsletterDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetNewsletterDto>> UpdateNewsletter(string newsletterId, UpdateNewsletterDto model)
        {
            var checkForNewsletter = await _repositoryManager.Newsletter.GetNewsletter(newsletterId, true);

            if (checkForNewsletter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetNewsletterDto>()
                {
                    Message = "Newsletter does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            await _repositoryManager.EmailList.RemoveEmailLists(checkForNewsletter.Data.Emails);

            var emailsToAdd = new List<EmailList>();

            foreach (var source in model.Emails)
            {

               emailsToAdd.Add(new EmailList()
                {
                    NewsletterId = checkForNewsletter.Data.Id,
                    Email = source.Email

                });

            }

            checkForNewsletter.Data.Emails = emailsToAdd;

            var updateResult = await _repositoryManager.Newsletter.UpdateNewsletter(checkForNewsletter.Data, true);

            return new ServiceResponseModel<GetNewsletterDto>()
            {
                Data = mapper.Map<GetNewsletterDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetNewsletterDto>> AddEmail(string newsletterId, UpdateNewsletterDto model)
        {
            var checkForNewsletter = await _repositoryManager.Newsletter.GetNewsletter(newsletterId, true);

            if (checkForNewsletter.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetNewsletterDto>()
                {
                    Message = "Newsletter does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            //await _repositoryManager.EmailList.RemoveEmailLists(checkForNewsletter.Data.Emails);

            var emailsToAdd = new List<EmailList>();

            foreach (var source in model.Emails)
            {

               emailsToAdd.Add(new EmailList()
                {
                    NewsletterId = checkForNewsletter.Data.Id,
                    Email = source.Email

                });

            }

            //checkForNewsletter.Data.Emails = emailsToAdd;

            var update = await _repositoryManager.EmailList.AddMultipleEmails(emailsToAdd, true);
            if (update.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetNewsletterDto>()
                {
                    Message = "Failed to Add Email",
                    Status = ResponseStatus.Failed
                };
            }

            var updateResult = await _repositoryManager.Newsletter.GetNewsletter(checkForNewsletter.Data.Id, true);

            return new ServiceResponseModel<GetNewsletterDto>()
            {
                Data = mapper.Map<GetNewsletterDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
