using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Contracts
{
    public interface IEmailListRepository
    {
       Task<ServiceResponseModel<EmailList>> AddMultipleEmails(List<EmailList> emails, bool trackChanges);
       Task<ServiceResponseModel<bool>> RemoveEmailLists(List<EmailList> items);
        
    }
}
