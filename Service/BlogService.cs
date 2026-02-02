using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Service.Contracts;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Service
{
    public class BlogService : IBlogService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper mapper;

        public BlogService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetBlogDto>> AddBlog(AddBlogDto blogDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(blogDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetBlogDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            
            var blogToAdd = new Blog()
            {
                Headline = blogDto.Headline,
                Story = blogDto.Story,
                RestaurantId = blogDto.RestaurantId
            };


            var createResult = await _repositoryManager.Blog
                .AddBlog(blogToAdd, trackChanges);

            return new ServiceResponseModel<GetBlogDto>()
            {
                Data = mapper.Map<GetBlogDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetBlogDto>>> GetAllBlog(string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetBlogDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var blog = await _repositoryManager.Blog
                .GetAllBlog(restaurantId, false);

            return new ServiceResponseModel<List<GetBlogDto>>()
            {
                Data = mapper.Map<List<GetBlogDto>>(blog.Data),
                Message = blog.Message,
                Status = blog.Status
            };
        }
        

        public async Task<ServiceResponseModel<GetBlogDto>> GetBlog(string blogId, bool trackChanges)
        {
            var result = await _repositoryManager.Blog.GetBlog(blogId, trackChanges);

            return new ServiceResponseModel<GetBlogDto>()
            {
                Data = mapper.Map<GetBlogDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetBlogDto>> ToggleBlog(string blogId)
        {
            var checkForBlog = await _repositoryManager.Blog.GetBlog(blogId, true);

            if (checkForBlog.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetBlogDto>()
                {
                    Message = "Blog not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForBlog.Data.IsActive = !checkForBlog.Data.IsActive;
            var updateResult = await _repositoryManager.Blog.UpdateBlog(checkForBlog.Data, true);

            return new ServiceResponseModel<GetBlogDto>()
            {
                Data = mapper.Map<GetBlogDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetBlogDto>> UpdateBlog(string blogId, UpdateBlogDto model)
        {
            var checkForBlog = await _repositoryManager.Blog.GetBlog(blogId, true);

            if (checkForBlog.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetBlogDto>()
                {
                    Message = "Blog does not exist",
                    Status = ResponseStatus.NotFound
                };
            }
          
            checkForBlog.Data.Story = model.Story;
            checkForBlog.Data.Headline = model.Headline;

            var updateResult = await _repositoryManager.Blog.UpdateBlog(checkForBlog.Data, true);


            return new ServiceResponseModel<GetBlogDto>()
            {
                Data = mapper.Map<GetBlogDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }
    }
}
