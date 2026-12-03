using eCommerce.Domain.ViewModels;

namespace eCommerce.Application.Contracts;

public interface IProductRepository
{
    Task<ProductSearchVm> GetProductsAsync(ProductSearchVm searchVm);
}