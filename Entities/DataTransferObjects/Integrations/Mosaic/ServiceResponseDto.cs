

// namespace Entities.DataTransferObjects.Integrations.Mosaic
// {


//     public class CustomResponse<T>
//         {
//             public ResponseStatus Response { get; set; }
//             public T Data { get; set; }
//             public string Message { get; set; }

//             public CustomResponse()
//             {
//             }

//             public CustomResponse(ResponseStatus response, T data, string message)
//             {
//                 Response = response;
//                 Data = data;
//                 Message = message;
//             }
//         }
//         public class ServiceError<T>
//         {
//             public CustomResponse<T> AuthError()
//             {
//                 return new CustomResponse<T>()
//                 {
//                     Message = "You cannot perform this action",
//                     Response = ResponseStatus.Unauthorized
//                 };
//             }
//         public CustomResponse<T> NullError()
//         {
//             return new CustomResponse<T>()
//             {
//                 Message = "Value cannot be null",
//                 Response = ResponseStatus.BadRequest
//             };
//         }
//         public CustomResponse<T> UpdateError()
//         {
//             return new CustomResponse<T>()
//             {
//                 Message = "Unable to update",
//                 Response = ResponseStatus.Failed
//             };
//         }

//         public CustomResponse<T> DeleteError()
//         {
//             return new CustomResponse<T>()
//             {
//                 Message = "Unable to delete",
//                 Response = ResponseStatus.Failed
//             };
//         }

//         public CustomResponse<T> DeactivateError()
//         {
//             return new CustomResponse<T>()
//             {
//                 Message = "Unable to deactivate",
//                 Response = ResponseStatus.Failed
//             };
//         }

//         public CustomResponse<T> FindError()
//         {
//             return new CustomResponse<T>()
//             {
//                 Message = "Not found",
//                 Response = ResponseStatus.NotFound
//             };
//         }

//         public CustomResponse<T> CreateError()
//         {
//             return new CustomResponse<T>()
//             {
//                 Message = "Unable to create",
//                 Response = ResponseStatus.Failed
//             };
//         }
//     }
// }
