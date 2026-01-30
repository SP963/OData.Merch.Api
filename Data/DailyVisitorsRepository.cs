using Dapper;
using Microsoft.Data.SqlClient;
using OData.Merch.Api.Models;

namespace OData.Merch.Api.Data;

public class DailyVisitorsRepository : IDailyVisitorsRepository
{
    private readonly IConfiguration _config;

    public DailyVisitorsRepository(IConfiguration config)
    {
        _config = config;
    }

    public async Task<IEnumerable<DailyVisitorsDto>> GetAllAsync()
    {
        var sql = """
            SELECT
                VisitDate,
                VisitorsCount
            FROM DailyVisitors
        """;

        using var conn = new SqlConnection(
            _config.GetConnectionString("SqlServerDb"));

        return await conn.QueryAsync<DailyVisitorsDto>(sql);
    }
}
