using InterLogis.Domain.Exceptions;
using InterLogis.Domain.Services.RestAPI;
using System.Net.Http;

namespace InterLogis.Interfaces.Helpers
{
    public interface IHttpClientResultDTO
    {
        public Task<List<T>> GetList<T>(string url);
        public Task<T> Get<T>(string url);

        public string GetURLGenerate<T2>(string url, T2 filters) where T2 : PagedFiltersDTO;
        public Task<PagedResultDTO<T>> GetPages<T, T2>(string url, T2 filters) where T2 : PagedFiltersDTO;
    }
}
