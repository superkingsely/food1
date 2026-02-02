using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.Mosaic;

namespace FoodEase.Presentation
{
    [Route("api/[controller]")]
    [ApiController]
    public class ControllerResponse : ControllerBase
    {
        private readonly IMapper mapper;

        public ControllerResponse()
        {


        }

        public ControllerResponse(IMapper mapper)
        {
            this.mapper = mapper;
        }

        public IActionResult ReturnResponse<T>(ServiceResponseModel<T> customResponse)
        {
            switch (customResponse.Status)
            {
                case ResponseStatus.BadRequest:
                    ModelState.AddModelError($"{customResponse.Status}", customResponse.Message);
                    return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));

                case ResponseStatus.NotFound:
                    ModelState.AddModelError($"{customResponse.Status}", customResponse.Message);
                    return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));

                case ResponseStatus.Failed:
                    ModelState.AddModelError($"{customResponse.Status}", customResponse.Message);
                    return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));

                case ResponseStatus.Conflict:
                    ModelState.AddModelError($"{customResponse.Status}", customResponse.Message);
                    return Conflict(ResponseBuilder.BuildResponse<object>(ModelState, null));

                case ResponseStatus.Success:
                    return Ok(ResponseBuilder.BuildResponse<object>(null, customResponse.Data == null ? customResponse.Status : customResponse.Data));

                default:
                    ModelState.AddModelError($"{customResponse.Status}", customResponse.Message);
                    return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }

        public IActionResult ReturnResponseWithMap<T, E>(ServiceResponseModel<T> customResponse) where T : class where E : class
        {
            switch (customResponse.Status)
            {
                case ResponseStatus.BadRequest:
                    ModelState.AddModelError($"{customResponse.Status}", customResponse.Message);
                    return BadRequest(ResponseBuilder.BuildResponse<object>(ModelState, null));

                case ResponseStatus.NotFound:
                    ModelState.AddModelError($"{customResponse.Status}", customResponse.Message);
                    return NotFound(ResponseBuilder.BuildResponse<object>(ModelState, null));

                case ResponseStatus.Failed:
                    ModelState.AddModelError($"{customResponse.Status}", customResponse.Message);
                    return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));

                case ResponseStatus.Conflict:
                    ModelState.AddModelError($"{customResponse.Status}", customResponse.Message);
                    return Conflict(ResponseBuilder.BuildResponse<object>(ModelState, null));

                case ResponseStatus.Success:
                    return Ok(ResponseBuilder.BuildResponse<object>(null, mapper.Map<E>(customResponse.Data)));

                default:
                    ModelState.AddModelError($"{customResponse.Status}", customResponse.Message);
                    return UnprocessableEntity(ResponseBuilder.BuildResponse<object>(ModelState, null));
            }
        }
    }
}
