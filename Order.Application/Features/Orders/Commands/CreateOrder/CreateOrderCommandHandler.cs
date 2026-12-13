using MediatR;
using Order.Application.DTOs;
using Order.Application.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Application.Features.Orders.Commands.CreateOrder
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, bool>
    {
        private readonly IOrderService _service;

        public CreateOrderCommandHandler(IOrderService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(CreateOrderCommand request,CancellationToken cancellationToken)
        {
            await _service.CreateAsync(
                new CreateOrderDto
                {
                    ProductId = request.ProductId,
                    Quantity = request.Quantity,
                    TotalAmount = request.TotalAmount
                });

            return true;
        }
    }
}
