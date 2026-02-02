
using System.Net;


namespace Entities.DataTransferObjects
{
    public static class ResponseBreaker<T>
    {
        public static ServiceResponseModel<T> BreakDown(HttpResponseMessage response, GlobalResponse<T> message)
        {
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return new ServiceResponseModel<T>() { Message = $"{string.Join(":", message?.Errors.Select(c => string.Join(" ", c.ErrorMessages)))}", Status = ResponseStatus.NotFound };
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                return new ServiceResponseModel<T>() { Message = $"{string.Join(" ", message?.Errors.Select(c => string.Join(" ", c.ErrorMessages)))}", Status = ResponseStatus.BadRequest };
            }

            if (response.StatusCode == HttpStatusCode.UnprocessableEntity)
            {
                return new ServiceResponseModel<T>() { Message = $"{string.Join(" ", message?.Errors.Select(c => string.Join(" ", c.ErrorMessages)))}", Status = ResponseStatus.Failed };
            }

            if (response.StatusCode != HttpStatusCode.OK)
            {
                return new ServiceResponseModel<T>() { Message = $"{string.Join(" ", message?.Errors.Select(c => string.Join(" ", c.ErrorMessages)))}", Status = ResponseStatus.Failed };
            }

            return new ServiceResponseModel<T>() { Data = message.Data, Status = ResponseStatus.Success };

        }
    }

    public static class WhatsappResponseBreaker<T>
    {
        public static ServiceResponseModel<T> BreakDown(HttpResponseMessage response, WhatsappResponse<T> message)
        {
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return new ServiceResponseModel<T>() { Message = $"{string.Join(":", message?.Errors.Select(c => string.Join(" ", c.ErrorMessages)))}", Status = ResponseStatus.NotFound };
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                return new ServiceResponseModel<T>() { Message = $"{string.Join(" ", message?.Errors.Select(c => string.Join(" ", c.ErrorMessages)))}", Status = ResponseStatus.BadRequest };
            }

            if (response.StatusCode == HttpStatusCode.UnprocessableEntity)
            {
                return new ServiceResponseModel<T>() { Message = $"{string.Join(" ", message?.Errors.Select(c => string.Join(" ", c.ErrorMessages)))}", Status = ResponseStatus.Failed };
            }

            if (response.StatusCode != HttpStatusCode.OK)
            {
                return new ServiceResponseModel<T>() { Message = $"{string.Join(" ", message?.Errors.Select(c => string.Join(" ", c.ErrorMessages)))}", Status = ResponseStatus.Failed };
            }

            return new ServiceResponseModel<T>() { Data = message.Data, Status = ResponseStatus.Success };

        }
    }

    public static class BondResponseBreaker<T>
    {
        public static ServiceResponseModel<T> BreakDown(HttpResponseMessage response, GlobalResponse<T> message, string error)
        {
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return new ServiceResponseModel<T>() { Message = $"{string.Join(":", message?.Errors.Select(c => string.Join(" ", c.ErrorMessages)))}", Status = ResponseStatus.NotFound };
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                return new ServiceResponseModel<T>() { Message = error, Status = ResponseStatus.BadRequest };
            }

            if (response.StatusCode == HttpStatusCode.UnprocessableEntity)
            {
                return new ServiceResponseModel<T>() { Message = $"{string.Join(" ", message?.Errors.Select(c => string.Join(" ", c.ErrorMessages)))}", Status = ResponseStatus.Failed };
            }

            if (response.StatusCode != HttpStatusCode.OK)
            {
                return new ServiceResponseModel<T>() { Message = $"{string.Join(" ", message?.Errors.Select(c => string.Join(" ", c.ErrorMessages)))}", Status = ResponseStatus.Failed };
            }

            return new ServiceResponseModel<T>() { Data = message.Data, Status = ResponseStatus.Success, Message = error };

        }
    }

    public static class IntResponseBreaker<T>
    {
        public static ServiceResponseModel<T> BreakDown(HttpResponseMessage response, ServiceResponseModel<T> message, string error)
        {
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return new ServiceResponseModel<T>() { Message = message?.Message, Status = ResponseStatus.NotFound };
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                return new ServiceResponseModel<T>() { Message = error, Status = ResponseStatus.BadRequest };
            }

            if (response.StatusCode == HttpStatusCode.UnprocessableEntity)
            {
                return new ServiceResponseModel<T>() { Message = message?.Message, Status = ResponseStatus.Failed };
            }

            if (response.StatusCode != HttpStatusCode.OK)
            {
                return new ServiceResponseModel<T>() { Message = message?.Message, Status = ResponseStatus.Failed };
            }

            return new ServiceResponseModel<T>() { Data = message.Data, Status = ResponseStatus.Success, Message = error };

        }
    }
}
