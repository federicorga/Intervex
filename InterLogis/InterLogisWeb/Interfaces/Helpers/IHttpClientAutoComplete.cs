using InterLogis.Domain.Interfaces;
using MudBlazor;

namespace InterLogis.Interfaces.Helpers
{
    public interface IHttpClientAutoComplete
    {
        public void LoadData<T>(ref List<T> searcheables, string URL) where T : ISearcheable;
    }
}
