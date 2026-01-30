using Dapper;
using Microsoft.Data.SqlClient;
using OData.Merch.Api.Models;

namespace OData.Merch.Api.Data;

public class DigiPhotoSalesRepository : IDigiPhotoSalesRepository
{
    private readonly IConfiguration _config;

    public DigiPhotoSalesRepository(IConfiguration config)
    {
        _config = config;
    }

    public async Task<IEnumerable<DigiPhotoSalesDto>> GetAllAsync()
    {
        var sql = """
            SELECT
                SalesDate,
                ShopName,
                TotalSales,
                MTDSales,
                YTDSales
            FROM DigiPhotoSales
        """;

        using var conn = new SqlConnection(
            _config.GetConnectionString("SqlServerDb"));

        return await conn.QueryAsync<DigiPhotoSalesDto>(sql);
    }
}

