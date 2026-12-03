using eCommerce.Domain;
using System.Collections.Generic;

namespace eCommerce.Domain.ViewModels;

public class ProductSearchVm
{
    // Search and filter properties
    public string? SearchTerm { get; set; }

    public string? ShoeType { get; set; }

    public string? Gender { get; set; }

    public double? MinPrice { get; set; }

    public double? MaxPrice { get; set; }

    // Pagination properties
    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 8;

    // Product records
    public List<Product> Products { get; set; } = new();

    // Pagination information
    public int TotalRecords { get; set; }

    public int TotalPages { get; set; }
}