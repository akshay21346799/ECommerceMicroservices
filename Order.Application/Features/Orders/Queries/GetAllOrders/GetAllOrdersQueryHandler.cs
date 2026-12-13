using MediatR;
using Order.Application.DTOs;
using Order.Application.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Application.Features.Orders.Queries.GetAllOrders
{
    public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery,List<OrderDto>>
    {
        private readonly IOrderService _service;

        public GetAllOrdersQueryHandler(IOrderService service)
        {
            _service = service;
        }

        public async Task<List<OrderDto>> Handle(GetAllOrdersQuery request,CancellationToken cancellationToken)
        {
            return await _service.GetAllAsync();
        }
    }
}
