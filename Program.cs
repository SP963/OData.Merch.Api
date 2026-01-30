using Microsoft.AspNetCore.OData;
using Microsoft.OData.ModelBuilder;
using OData.Merch.Api.Models;
using OData.Merch.Api.Data;
using OData.Merch.Api.Security;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Controllers + OData
builder.Services
    .AddControllers()
    .AddOData(opt =>
        opt.AddRouteComponents("odata", GetEdmModel())
           .Select()
           .Filter()
           .OrderBy()
           .Count()
           .SetMaxTop(1000));

// 🔹 Repositories
builder.Services.AddScoped<IDailyVisitorsRepository, DailyVisitorsRepository>();
builder.Services.AddScoped<IShopSalesSummaryRepository, ShopSalesSummaryRepository>();
builder.Services.AddScoped<IDigiPhotoSalesRepository, DigiPhotoSalesRepository>();

// 🔹 OpenAPI (Swagger JSON)
builder.Services.AddOpenApi();

var app = builder.Build();

// 🔹 Development OpenAPI endpoint
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// 🔹 Basic Auth must be BEFORE MapControllers
app.UseMiddleware<BasicAuthMiddleware>();

// 🔹 THIS IS CRITICAL
app.MapControllers();

app.Run();


// ================= EDM MODEL =================
static Microsoft.OData.Edm.IEdmModel GetEdmModel()
{
    var builder = new ODataConventionModelBuilder();

    builder.EntitySet<DailyVisitorsDto>("DailyVisitors")
        .EntityType.HasKey(x => x.SNo);

    builder.EntitySet<ShopSalesSummaryDto>("ShopSalesSummary")
        .EntityType.HasKey(x => x.SNo);

    builder.EntitySet<DigiPhotoSalesDto>("DigiPhotoSales")
        .EntityType.HasKey(x => x.SNo);

    return builder.GetEdmModel();
}
