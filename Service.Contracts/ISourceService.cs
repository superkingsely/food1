using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface ISourceService
    {
        Task<ServiceResponseModel<List<GetSourceDto>>> GetAllSources();

        Task<ServiceResponseModel<GetSourceDto>> GetSource(string sourceId, bool trackChanges);

        Task<ServiceResponseModel<GetSourceDto>> AddSource(AddSourceDto sourceDto, bool trackChanges);

        Task<ServiceResponseModel<GetSourceDto>> UpdateSource(string sourceId, UpdateSourceDto model);

        Task<ServiceResponseModel<GetSourceDto>> ToggleSource(string sourceId);
    }
}
