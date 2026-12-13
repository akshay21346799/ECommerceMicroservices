using Product.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<List<ProductModel>> GetAllAsync();

        Task<ProductModel?> GetByIdAsync(int id);

        Task AddAsync(ProductModel product);

        Task UpdateAsync(ProductModel product);

        Task DeleteAsync(int id);
    }
}
