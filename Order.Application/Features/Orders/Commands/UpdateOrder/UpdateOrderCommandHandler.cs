using MediatR;
using Order.Application.DTOs;
using Order.Application.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Application.Features.Orders.Commands.UpdateOrder
{
    public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand, bool>
    {
        private readonly IOrderService _service;

        public UpdateOrderCommandHandler(IOrderService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(UpdateOrderCommand request,CancellationToken cancellationToken)
        {
            await _service.UpdateAsync(request.Id,
                new UpdateOrderDto
                {
                    ProductId = request.ProductId,
                    Quantity = request.Quantity,
                    TotalAmount = request.TotalAmount
                });

            return true;
        }
    }
}
