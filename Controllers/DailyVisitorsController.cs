using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.AspNetCore.Mvc;
using OData.Merch.Api.Data;

namespace OData.Merch.Api.Controllers;

public class DailyVisitorsController : ODataController
{
    private readonly IDailyVisitorsRepository _repo;

    public DailyVisitorsController(IDailyVisitorsRepository repo)
    {
        _repo = repo;
    }

    [EnableQuery]
    public async Task<IActionResult> Get()
    {
        return Ok(await _repo.GetAllAsync());
    }
}
