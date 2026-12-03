using eCommerce.Application.Contracts;
using eCommerce.Domain;
using eCommerce.Domain.ViewModels;

namespace eCommerce.Application.Services;

public class ProductService
{
    private readonly ICommonRepository<Product> _productsRepository;
    private readonly IProductRepository _productRepository;

    public ProductService(
        ICommonRepository<Product> productsRepository,
        IProductRepository productRepository)
    {
        _productsRepository = productsRepository;
        _productRepository = productRepository;
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await _productsRepository.GetAllAsync();
    }

    public async Task<Product> GetProductDetailsAsync(int productid)
    {
        return await _productsRepository.GetByIdAsync(productid);
    }

    // Filtering and Pagination
    public async Task<ProductSearchVm> GetProductsAsync(ProductSearchVm searchVm)
    {
        return await _productRepository.GetProductsAsync(searchVm);
    }
}