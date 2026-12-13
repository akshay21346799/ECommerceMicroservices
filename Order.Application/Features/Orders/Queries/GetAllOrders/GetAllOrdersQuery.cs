using MediatR;
using Order.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Application.Features.Orders.Queries.GetAllOrders
{
    public record GetAllOrdersQuery() : IRequest<List<OrderDto>>;
}
