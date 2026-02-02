using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class SourceService : ISourceService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public SourceService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetSourceDto>> AddSource(AddSourceDto sourceDto, bool trackChanges)
        {

            var SourceToAdd = new Source()
            {
                Name = sourceDto.Name.Trim(),
                
            };

            var createResult = await _repositoryManager.Source
                .AddSource(SourceToAdd, trackChanges);

            return new ServiceResponseModel<GetSourceDto>()
            {
                Data = mapper.Map<GetSourceDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetSourceDto>>> GetAllSources()
        {
            var source = await _repositoryManager.Source
                .GetAllSources(false);

            return new ServiceResponseModel<List<GetSourceDto>>()
            {
                Data = mapper.Map<List<GetSourceDto>>(source.Data),
                Message = source.Message,
                Status = source.Status
            };
        }

        public async Task<ServiceResponseModel<GetSourceDto>> GetSource(string sourceId, bool trackChanges)
        {
            var result = await _repositoryManager.Source.GetSource(sourceId, trackChanges);

            return new ServiceResponseModel<GetSourceDto>()
            {
                Data = mapper.Map<GetSourceDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetSourceDto>> ToggleSource(string sourceId)
        {
            var checkForSource = await _repositoryManager.Source.GetSource(sourceId, true);

            if (checkForSource.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetSourceDto>()
                {
                    Message = "Source not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForSource.Data.IsActive = !checkForSource.Data.IsActive;
            var updateResult = await _repositoryManager.Source.UpdateSource(checkForSource.Data, true);

            return new ServiceResponseModel<GetSourceDto>()
            {
                Data = mapper.Map<GetSourceDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetSourceDto>> UpdateSource(string sourceId, UpdateSourceDto model)
        {
            var checkForSource = await _repositoryManager.Source.GetSource(sourceId, true);

            if (checkForSource.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetSourceDto>()
                {
                    Message = "Source does not exist",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForSource.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForSource.Data.Name : model.Name;
            


            var updateResult = await _repositoryManager.Source.UpdateSource(checkForSource.Data, true);


            return new ServiceResponseModel<GetSourceDto>()
            {
                Data = mapper.Map<GetSourceDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
