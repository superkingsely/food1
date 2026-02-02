using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface ITransformationService
    {
        Task<ServiceResponseModel<List<GetTransformationDto>>> GetAllTransformations();
        Task<ServiceResponseModel<List<GetTransformationDto>>> GetAllTransformationsByRestaurant(DateFilter model, string restaurantId);

        Task<ServiceResponseModel<GetTransformationDto>> GetTransformation(string transformationId, bool trackChanges);

        Task<ServiceResponseModel<GetTransformationDto>> AddTransformation(CreateTransformationDto TransformationDto, bool trackChanges);

        Task<ServiceResponseModel<GetTransformationDto>> AcceptTransformation(string transformationId, string userId);
        Task<ServiceResponseModel<GetTransformationDto>> RejectTransformation(string transformationId, string userId);

        Task<ServiceResponseModel<GetTransformationDto>> UpdateTransformation(string transformationId, UpdateTransformationDto model);

        Task<ServiceResponseModel<GetTransformationDto>> ToggleTransformation(string transformationId);
    }
}
