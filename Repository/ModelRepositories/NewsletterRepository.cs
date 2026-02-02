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
    internal class NewsletterRepository : RepositoryBase<Newsletter>, INewsletterRepository
    {
        public NewsletterRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<Newsletter>> AddNewsletter(Newsletter newsletter, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(newsletter);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Newsletter>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == newsletter.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Newsletter>()
                {
                    Message = "Failed to create Newsletter",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<Newsletter>>> GetAllNewsletter(string restaurantId, bool trackChanges)
        {
            var newsletter = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.Restaurant)
                .Include(c => c.Emails)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (newsletter.Count <= 0)
            {
                return new ServiceResponseModel<List<Newsletter>>()
                {
                    Message = "No content",
                    Data = new List<Newsletter>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<Newsletter>>()
                {
                    Status = ResponseStatus.Success,
                    Data = newsletter,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<Newsletter>> GetNewsletter(string newsletterId, bool trackChanges)
        {
            var newsletter = await ListAll(trackChanges)
            .Include(c => c.Restaurant)
            .Include(c => c.Emails)
            .OrderByDescending(c => c.DateCreated)
            .FirstOrDefaultAsync(c => c.Id == newsletterId); 

            if (newsletter is null)
            {
                return new ServiceResponseModel<Newsletter>()
                {
                    Message = "Newsletter not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Newsletter>()
                {
                    Data = newsletter,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveNewsletter(Newsletter newsletter)
        {
            if (!await Delete(newsletter))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Newsletter"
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

        public async Task<ServiceResponseModel<Newsletter>> UpdateNewsletter(Newsletter newNewsletter, bool trackChanges)
        {
            await Update(newNewsletter);
            return await GetNewsletter(newNewsletter.Id, trackChanges);
        }
    }
}
