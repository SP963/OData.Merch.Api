using OData.Merch.Api.Models;

namespace OData.Merch.Api.Data;

public interface IDailyVisitorsRepository
{
    Task<IEnumerable<DailyVisitorsDto>> GetAllAsync();
}
