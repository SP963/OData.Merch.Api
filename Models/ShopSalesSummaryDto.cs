namespace OData.Merch.Api.Models;

public class ShopSalesSummaryDto
{
    public int SNo { get; set; }
    public DateTime SalesDate { get; set; }
    public string ShopName { get; set; } = string.Empty;
    public decimal TotalSales { get; set; }
    public decimal MTDSales { get; set; }
    public decimal YTDSales { get; set; }
}
