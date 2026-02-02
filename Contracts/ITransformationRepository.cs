using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;

namespace Contracts
{
    public interface ITransformationRepository
    {
        IQueryable<Transformation> ListAllTransformation ( bool trackChanges);
        Task<ServiceResponseModel<List<Transformation>>> GetAllTransformations(bool trackChanges);
        Task<ServiceResponseModel<List<Transformation>>> GetAllTransformationsByRestaurant(DateFilter model, string restaurantId, bool trackChanges);
        Task<ServiceResponseModel<Transformation>> AddTransformation(Transformation transformation, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveTransformation(Transformation transformation);

        Task<ServiceResponseModel<Transformation>> GetTransformation(string transformationId, bool trackChanges);

        Task<ServiceResponseModel<Transformation>> UpdateTransformation(Transformation transformation, bool trackChanges);
    }
}
