using InterLogis.Domain.Interfaces;
//using InterLogis.Domain.MudBlazor;

namespace InterLogis.Domain.Services.OrderService.DTO
{
    public class OrderStatusDTO : ISearcheable
    {
        public long Id { get; set; }

        public string Description { get; set; }

        public string GetDescriptionForSearch() => this.Description;

        public long GetId() => this.Id;
    }
}
