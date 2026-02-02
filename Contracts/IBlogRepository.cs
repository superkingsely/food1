using Entities.DatabaseModels;
using Entities.DataTransferObjects;

namespace Contracts
{
    public interface IBlogRepository
    {
        Task<ServiceResponseModel<List<Blog>>> GetAllBlog(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<Blog>> AddBlog(Blog Blog, bool trackChanges);

        Task<ServiceResponseModel<bool>> RemoveBlog(Blog Blog);

        Task<ServiceResponseModel<Blog>> GetBlog(string BlogId, bool trackChanges);

        Task<ServiceResponseModel<Blog>> UpdateBlog(Blog newBlog, bool trackChanges);
    }
}
