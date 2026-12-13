using Order.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Application.Services
{
    public interface IOrderService
    {
        Task<List<OrderDto>> GetAllAsync();
        Task<OrderDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateOrderDto dto);
        Task UpdateAsync(int id,UpdateOrderDto dto);
        Task DeleteAsync(int id);
    }
}
