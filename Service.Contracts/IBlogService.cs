using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IBlogService
    {
        Task<ServiceResponseModel<List<GetBlogDto>>> GetAllBlog(string restaurantId, bool trackChanges);

        Task<ServiceResponseModel<GetBlogDto>> GetBlog(string BlogId, bool trackChanges);

        Task<ServiceResponseModel<GetBlogDto>> AddBlog(AddBlogDto BlogDto, bool trackChanges);

        Task<ServiceResponseModel<GetBlogDto>> UpdateBlog(string BlogId, UpdateBlogDto model);

        Task<ServiceResponseModel<GetBlogDto>> ToggleBlog(string BlogId);
    }
}
