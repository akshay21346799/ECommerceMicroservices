using Order.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Domain.Interfaces
{
    public interface IOrderRepository
    {
        Task<List<OrderModel>> GetAllAsync();

        Task<OrderModel?> GetByIdAsync(int id);

        Task AddAsync(OrderModel order);

        Task UpdateAsync(OrderModel order);

        Task DeleteAsync(int id);
    }
}
