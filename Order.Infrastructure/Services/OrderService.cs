using AutoMapper;
using Order.Application.DTOs;
using Order.Application.Services;
using Order.Domain.Entities;
using Order.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly IMapper _mapper;

        public OrderService(IOrderRepository repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<OrderDto>> GetAllAsync()
        {
            var orders = await _repository.GetAllAsync();
            return _mapper.Map<List<OrderDto>>(orders);
        }

        public async Task<OrderDto?> GetByIdAsync(int id)
        {
            var order = await _repository.GetByIdAsync(id);

            if (order == null)
                return null;

            return _mapper.Map<OrderDto>(order);
        }

        public async Task CreateAsync(CreateOrderDto dto)
        {
            var order = _mapper.Map<OrderModel>(dto);

            order.OrderDate = DateTime.Now;

            await _repository.AddAsync(order);
        }

        public async Task UpdateAsync(int id,UpdateOrderDto dto)
        {
            var order = await _repository.GetByIdAsync(id);

            if (order == null)
                return;

            order.ProductId = dto.ProductId;
            order.Quantity = dto.Quantity;
            order.TotalAmount = dto.TotalAmount;

            await _repository.UpdateAsync(order);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
