using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterLogis.Domain.Services.RestAPI
{
    public class ResultGridDTO<T> : ResultDTO
    {
        public List<T> Result { get; set; }
        public int Total { get; set; }
        public int Pages { get; set; }
    }

    public class ResultDTO<T> : ResultDTO
    {
        public T PayLoad { get; set; } // Aca es donde se agrega los objetos o dominios(Products, orders)
    }

    public class PagedResultDTO<T> : ResultDTO<List<T>>
    {
        public int TotalItems { get; set; }
    }

    public class PagedFiltersDTO
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string? Filter { get; set; } = "";
        public int? Sort { get; set; } = null;
        public string? Column { get; set; } = null;

        public PagedFiltersDTO()
        {
            this.Filter = "";
        }

       public int GetPageSize()
        {
            return this.PageSize == 0 ? 100 : this.PageSize;
        }
       

    }

    public class ResultDTO
    {
        public bool Success { get; set; }

        public List<MessageDTO> Messages { get; set; }

        public long Code { get; set; }

        public ResultDTO()
        {
            this.Messages = new List<MessageDTO>();
            this.Success = true;
            this.Code = 200;
        }

        public void AddMessages(MessageDTO message)
        {
            this.Messages.Add(message);
        }
    }

    public class MessageErrorDTO : MessageDTO
    {
        public MessageErrorDTO() : base("Error"){}
    }

    public class MessageWarningDTO : MessageDTO
    {
        public MessageWarningDTO() : base("Warning") { }
    }

    public abstract class MessageDTO
    {
        private string _Type { get; set; }
        public string Message {  get; set; }
        public string Type { get { return _Type; } }

        public MessageDTO(string type)
        {
            this._Type = type;
        }
    }
}
