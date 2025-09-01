using InterLogis.Domain.Interfaces;
using MudBlazor;
using InterLogis.Domain.Services.OrderService.DTO;
using InterLogis.Interfaces.Helpers;
using static System.Net.WebRequestMethods;

namespace InterLogis.Helpers.API
{
    public class HttpClientAutoComplete : IHttpClientAutoComplete
    {
        private readonly IHttpClientResultDTO _HttpClient;

        public HttpClientAutoComplete(HttpClientResultDTO httpClient)
        {
            this._HttpClient = httpClient;
        }

        public void LoadData<T>(ref List<T> searcheables, string URL) where T : ISearcheable
        {
            searcheables.Clear();
            var result = _HttpClient.GetList<T>("Order/Types").Result;
            searcheables.AddRange(result);
        }




    }


}
