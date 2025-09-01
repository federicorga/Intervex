using InterLogis.Domain.Exceptions;
using InterLogis.Domain.Services.OrderService.DTO;
using InterLogis.Domain.Services.RestAPI;

namespace BaseService
{
    public class BaseService
    {
        protected void SetError<T>(PagedResultDTO<T> result, Exception e)
        {
            result.Success = false;
            result.AddMessages(new MessageErrorDTO() { Message = e.Message });
        }

        protected void SetError<T>(PagedResultDTO<T> result, ExceptionInterLogis e)
        {
            result.Success = false;
            result.AddMessages(new MessageErrorDTO() { Message = e.Message });
            result.Code = e.Code;
        }
    }
}
