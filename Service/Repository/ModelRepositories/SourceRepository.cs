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
    internal class SourceRepository : RepositoryBase<Source>, ISourceRepository
    {
        public SourceRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<Source>> AddSource(Source source, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(source);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Source>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == source.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Source>()
                {
                    Message = "Failed to create Source",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<Source>>> GetAllSources(bool trackChanges)
        {
            var source = await ListAll(trackChanges)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (source.Count <= 0)
            {
                return new ServiceResponseModel<List<Source>>()
                {
                    Message = "No content",
                    Data = new List<Source>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<Source>>()
                {
                    Status = ResponseStatus.Success,
                    Data = source,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<Source>> GetSource(string sourceId, bool trackChanges)
        {
            var source = await FindByCondition(c => c.Id == sourceId, trackChanges);

            if (source is null)
            {
                return new ServiceResponseModel<Source>()
                {
                    Message = "Source not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Source>()
                {
                    Data = source,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveSource(Source source)
        {
            if (!await Delete(source))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Source"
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

        public async Task<ServiceResponseModel<Source>> UpdateSource(Source newSource, bool trackChanges)
        {
            await Update(newSource);
            return await GetSource(newSource.Id, trackChanges);
        }
    }
}
