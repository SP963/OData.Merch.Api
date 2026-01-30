using OData.Merch.Api.Models;

namespace OData.Merch.Api.Data;

public interface IShopSalesSummaryRepository
{
    Task<IEnumerable<ShopSalesSummaryDto>> GetAllAsync();
}