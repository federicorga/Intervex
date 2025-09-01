using InterLogis.Domain.Exceptions;
using InterLogis.Domain.Helpers.Extensions;
using InterLogis.Domain.Services.OrderService.DTO;
using InterLogis.Domain.Services.RestAPI;
using InterLogis.Interfaces.Helpers;
using Microsoft.AspNetCore.WebUtilities;
using MudBlazor.Charts;
using static System.Net.WebRequestMethods;

namespace InterLogis.Helpers.API
{
    public class HttpClientResultDTO : IHttpClientResultDTO
    {
        private readonly HttpClient _HttpClient;
        
        public HttpClientResultDTO(HttpClient httpClient)
        {
            this._HttpClient = httpClient;
        }

        public async Task<List<T>> GetList<T>(string url)
        {
            var response = await _HttpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                throw new ExceptionAutoComplete($"Error en el servidor.");

            var result = await response.Content.ReadFromJsonAsync<ResultDTO<List<T>>>();

            if (!result.Success)
                throw new ExceptionAutoComplete(result.Messages.First().Message, result.Code);

            return result.PayLoad;
        }

        public async Task<T> Get<T>(string url)
        {
            var response = await _HttpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                throw new ExceptionAutoComplete($"Error en el servidor.");

            var result = await response.Content.ReadFromJsonAsync<ResultDTO<T>>();

            if (!result.Success)
                throw new ExceptionAutoComplete(result.Messages.First().Message, result.Code);

            return result.PayLoad;
        }

        public string GetURLGenerate<T2>(string url, T2 filters) where T2 : PagedFiltersDTO
        {
            var queryParams = DictionaryEx.ToQueryDictionary(filters);
            var urlWithParams = QueryHelpers.AddQueryString(url, queryParams);

            return urlWithParams;
        }

        public async Task<PagedResultDTO<T>> GetPages<T, T2>(string url, T2 filters) where T2: PagedFiltersDTO
        {
            //var queryParams = DictionaryEx.ToQueryDictionary(filters);
            //var urlWithParams = QueryHelpers.AddQueryString(url, queryParams);
            var urlWithParams = GetURLGenerate(url, filters);
            var result = await _HttpClient.GetFromJsonAsync<PagedResultDTO<T>>(urlWithParams);

            if (!result.Success)
                throw new ExceptionAutoComplete(result.Messages.First().Message, result.Code);

            return result;
        }
    }
}
