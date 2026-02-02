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
    internal class BlogRepository : RepositoryBase<Blog>, IBlogRepository
    {
        public BlogRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<ServiceResponseModel<Blog>> AddBlog(Blog blog, bool trackChanges)
        {
            var isAddedSuccessfully = await Create(blog);

            if (isAddedSuccessfully)
            {
                return new ServiceResponseModel<Blog>()
                {
                    Data = await ListAll(trackChanges)
                    .FirstOrDefaultAsync(c => c.Id == blog.Id),
                    Status = ResponseStatus.Success,
                    Message = "success"
                };
            }
            else
            {
                return new ServiceResponseModel<Blog>()
                {
                    Message = "Failed to create Blog",
                    Status = ResponseStatus.Failed
                };
            }
        }

        public async Task<ServiceResponseModel<List<Blog>>> GetAllBlog(string restaurantId, bool trackChanges)
        {
            var blog = await ListAll(trackChanges)
                .Where(c => c.RestaurantId == restaurantId)
                .Include(c => c.Restaurant)
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();

            if (blog.Count <= 0)
            {
                return new ServiceResponseModel<List<Blog>>()
                {
                    Message = "No content",
                    Data = new List<Blog>(),
                    Status = ResponseStatus.NoContent
                };
            }
            else
            {
                return new ServiceResponseModel<List<Blog>>()
                {
                    Status = ResponseStatus.Success,
                    Data = blog,
                    Message = "success"
                };
            }
        }

        public async Task<ServiceResponseModel<Blog>> GetBlog(string blogId, bool trackChanges)
        {
            var blog = await ListAll(trackChanges)
            .Include(c => c.Restaurant)
            .OrderByDescending(c => c.DateCreated)
            .FirstOrDefaultAsync(c => c.Id == blogId); 

            if (blog is null)
            {
                return new ServiceResponseModel<Blog>()
                {
                    Message = "Blog not found",
                    Status = ResponseStatus.NotFound
                };
            }
            else
            {
                return new ServiceResponseModel<Blog>()
                {
                    Data = blog,
                    Message = "success",
                    Status = ResponseStatus.Success
                };
            }
        }

        public async Task<ServiceResponseModel<bool>> RemoveBlog(Blog blog)
        {
            if (!await Delete(blog))
            {
                return new ServiceResponseModel<bool>()
                {
                    Status = ResponseStatus.Failed,
                    Data = false,
                    Message = "failed to delete Blog"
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

        public async Task<ServiceResponseModel<Blog>> UpdateBlog(Blog newBlog, bool trackChanges)
        {
            await Update(newBlog);
            return await GetBlog(newBlog.Id, trackChanges);
        }
    }
}
