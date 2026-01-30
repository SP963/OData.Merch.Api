using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.AspNetCore.Mvc;
using OData.Merch.Api.Data;

namespace OData.Merch.Api.Controllers;

public class ShopSalesSummaryController : ODataController
{
    private readonly IShopSalesSummaryRepository _repo;

    public ShopSalesSummaryController(IShopSalesSummaryRepository repo)
    {
        _repo = repo;
    }

    [EnableQuery]
    public async Task<ActionResult> Get()
    {
        return Ok(await _repo.GetAllAsync());     
    }
}