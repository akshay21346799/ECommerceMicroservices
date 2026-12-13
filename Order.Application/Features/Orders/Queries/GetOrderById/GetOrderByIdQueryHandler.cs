using MediatR;
using Order.Application.DTOs;
using Order.Application.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Application.Features.Orders.Queries.GetOrderById
{
    public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery,OrderDto?>
    {
        private readonly IOrderService _service;

        public GetOrderByIdQueryHandler(IOrderService service)
        {
            _service = service;
        }

        public async Task<OrderDto?> Handle(GetOrderByIdQuery request,CancellationToken cancellationToken)
        {
            return await _service.GetByIdAsync(request.Id);
        }
    }
}
