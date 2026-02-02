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
    internal class EmailListRepository : RepositoryBase<EmailList>, IEmailListRepository
    {
        public EmailListRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
            
        }

        public async Task<ServiceResponseModel<EmailList>> AddMultipleEmails(List<EmailList> emails, bool trackChanges)
        {
            var isAddedSuccessfully = await AddRangeAsync(emails);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<EmailList>()
                {
                    
                    Status = ResponseStatus.Success,
                    Message = "Created Successfully"
                };
            }
            else
            {
                return new ServiceResponseModel<EmailList>()
                {
                    Message = "Failed to create",
                    Status = ResponseStatus.Failed
                };
            }
        }


        public async Task<ServiceResponseModel<bool>> RemoveEmailLists(List<EmailList> items)
        {
            if (!await DeleteRange(items))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete"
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

       
    }
}
