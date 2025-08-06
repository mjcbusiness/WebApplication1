using WebApplication1.Models.Dtos.Requests;
using WebApplication1.Models.Dtos.Responses;

namespace WebApplication1.Services.Interfaces
{
    public interface IProductService
    {
        Task<ProductResponseDto> CreateAsync(ProductRequestDto dto);
        Task<ProductResponseDto?> GetByIdAsync(int id);
        Task<IEnumerable<ProductResponseDto>> GetAllAsync();
    }
}
