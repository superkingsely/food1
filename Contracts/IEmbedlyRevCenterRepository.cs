using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface IEmbedlyRevCenterRepository
    {
        Task<ServiceResponseModel<EmbedlyRevCenter>> AddEmbedlyRevCenter(EmbedlyRevCenter embedlyRevCenter, bool trackChanges);
        IQueryable<EmbedlyRevCenter> ListAllEmbedlyRevCenter (bool trackChanges);
        Task<ServiceResponseModel<EmbedlyRevCenter>> GetEmbedlyRevCenter(string revenueCenterId, bool trackChanges);
    }
}
