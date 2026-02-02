using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface ISourceRepository
    {
        Task<ServiceResponseModel<List<Source>>> GetAllSources(bool trackChanges);

        Task<ServiceResponseModel<Source>> AddSource(Source source, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveSource(Source source);

        Task<ServiceResponseModel<Source>> GetSource(string sourceId, bool trackChanges);

        Task<ServiceResponseModel<Source>> UpdateSource(Source newSource, bool trackChanges);
    }
}
