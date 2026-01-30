using OData.Merch.Api.Models;

namespace OData.Merch.Api.Data;

public interface IDigiPhotoSalesRepository
{
    Task<IEnumerable<DigiPhotoSalesDto>> GetAllAsync();
}