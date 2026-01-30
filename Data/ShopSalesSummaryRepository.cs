using Dapper;
using Microsoft.Data.SqlClient;
using OData.Merch.Api.Models;

namespace OData.Merch.Api.Data;

public class ShopSalesSummaryRepository : IShopSalesSummaryRepository
{
    private readonly IConfiguration _config;

    public ShopSalesSummaryRepository(IConfiguration config)
    {
        _config = config;
    }

    public async Task<IEnumerable<ShopSalesSummaryDto>> GetAllAsync()
    {
        var sql = """
            SELECT
                SalesDate,
                ShopName,
                TotalSales,
                MTDSales,
                YTDSales
            FROM ShopSalesSummary
        """;

        using var conn = new SqlConnection(
            _config.GetConnectionString("SqlServerDb"));

        return await conn.QueryAsync<ShopSalesSummaryDto>(sql);
    }
}