using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DataTransferObjects
{
    public class ServiceResponseModel<T>
    {
        public T Data { get; set; }
        public string Message { get; set; }
        public int Total { get; set; }
        public ResponseStatus Status { get; set; }

        public ServiceResponseModel()
            {

            }

            public ServiceResponseModel(ResponseStatus response, T data, string message)
            {
                Status = response;
                Data = data;
                Message = message;
            }
            
    }

        public class ServiceError<T>
        {
            public ServiceResponseModel<T> AuthError()
            {
                return new ServiceResponseModel<T>()
                {
                    Message = "You cannot perform this action",
                    Status = ResponseStatus.Unauthorized
                };
            }
            public ServiceResponseModel<T> NullError()
            {
                return new ServiceResponseModel<T>()
                {
                    Message = "Value cannot be null",
                    Status = ResponseStatus.BadRequest
                };
            }
            public ServiceResponseModel<T> UpdateError()
            {
                return new ServiceResponseModel<T>()
                {
                    Message = "Unable to update",
                    Status = ResponseStatus.Failed
                };
            }

            public ServiceResponseModel<T> DeleteError()
            {
                return new ServiceResponseModel<T>()
                {
                    Message = "Unable to delete",
                    Status = ResponseStatus.Failed
                };
            }

            public ServiceResponseModel<T> DeactivateError()
            {
                return new ServiceResponseModel<T>()
                {
                    Message = "Unable to deactivate",
                    Status = ResponseStatus.Failed
                };
            }

            public ServiceResponseModel<T> FindError()
            {
                return new ServiceResponseModel<T>()
                {
                    Message = "Not found",
                    Status = ResponseStatus.NotFound
                };
            }

            public ServiceResponseModel<T> CreateError()
            {
                return new ServiceResponseModel<T>()
                {
                    Message = "Unable to create",
                    Status = ResponseStatus.Failed
                };
            }

             public ServiceResponseModel<T> BondCreateError()
            {
                return new ServiceResponseModel<T>()
                {
                    Message = "Unable to create",
                    Status = ResponseStatus.BadRequest
                };
            }
        }

    public enum ResponseStatus
    {
        Success, 
        Failed,
        NotFound,
        NoAccess,
        NoContent, 
        BadRequest,
        Conflict,
        Unauthorized
    }
}

